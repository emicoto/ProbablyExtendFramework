# Localization

文本本地化。每个 mod 的语言文本放在**它自己文件夹**的 `content/text/` 下，按“字段_语言”平铺成一个个 json，不分子文件夹，也不再全塞进一张语言 csv。

- **可以用**：PEFramework 的 `Host` / `Health`；换语言的事件订阅放在 Patches，由入口转给 `Localization.LocaleChanged`
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `LocKey.cs` | 对外入口：谁调就读谁的文件夹 |
| `TextBook.cs` | 指定 mod 的文本本（`LocKey.For(modId)`，替别的 mod 取文本时用） |
| `Localization.cs` | 读文件、缓存、认调用方是哪个 mod、语言回退链、切换语言 |

## 放哪

```
<mod 文件夹>/content/text/tips_en.json     字段 tips
<mod 文件夹>/content/text/tips_zh.json
<mod 文件夹>/content/text/ui_en.json       字段 ui
<mod 文件夹>/content/text/en.json          不分字段
```

字段只是文件名的前半段，不能带 `/`。

## 文件写法

```json
{
  "feedHint": { "1": "Feed it before dawn.", "2": "Water helps, too." },
  "daysLeft": "{0} days left",
  "intro": ["First line.", "Second line."]
}
```

- 键路径用点连起来：`feedHint.1`、`feedHint.2`。
- 数组按下标，从 0 起：`intro.0`、`intro.1`。
- 对象和数组都是“组”，可以整组取。
- `{0}` `{1}` 是参数位置，和 C# 的 `string.Format` 一样；文本里要显示花括号就写 `{{` `}}`。

## 用法

谁调就读谁的文件夹，不用传 mod ID：

```csharp
// BroodMeme 里
LocKey.Get("tips", "feedHint.1");             // tips_<语言>.json 里的 feedHint.1
LocKey.Get("tips", "daysLeft", 3);            // 带参数："3 days left"
LocKey.Group("tips", "feedHint");             // 整组：feedHint 下面的全部文本，按文件顺序
LocKey.Get("title");                          // 不分字段：<语言>.json 里的 title
LocKey.Has("tips", "feedHint");               // 有没有这条 / 这个组

// 框架自己里，同样的写法读的是框架文件夹
LocKey.Get("ui", "workshop.title");

// 替别的 mod 取文本（工具库、前置库）
LocKey.For("Lune.BroodMeme").Get("tips", "feedHint.1");

// 换语言后重画界面
LocKey.Changed += Redraw;
```

- `Get` 取单条，返回字符串；找不到返回键路径本身。
- `Group` 取整组，返回按文件顺序排好的文本列表；键路径指向单条时返回只有它一条的列表，找不到返回空列表。
- 认 mod 的办法：看调用 `LocKey` 的代码属于哪个程序集，对上 `ModLoader.Mods` 里那个 mod 的主程序集（带多个 DLL 的 mod，按 DLL 是否在它的文件夹里认）。按程序集记住，只认一次。

## 语言回退

按顺序找，第一个有这个键的文件生效：

1. 当前语言属于下面某一组时，按组内顺序逐个试：`zh-cn → zh-hans → zh → zh-sg`、`zh-tw → zh-hant → zh-hk → zh-mo`、`pt-br → ptbr → pt`。不属于任何一组就试原样（小写）。
2. 去掉 `-` 后面的部分（`fr-ca` → `fr`）。
3. `en`。
4. 都没有：返回键路径本身，日志里提示一次是哪个 mod、哪个文件、哪个键。

游戏报的语言是 `zh`、`ja`、`de`、`ru`、`fr`、`es`、`pl`、`ko`、`it`、`ptBR` 这类，所以中文文件写成 `tips_zh.json` 或 `tips_zh-cn.json` 都能找到。组是一张表（`Localization.cs` 的 `Aliases`），要加语言的别名就加一行。

## 读取与缓存

- 读文件走游戏的 `ModHelper.ReadModFileText`：读已知路径的文件不需要权限（包括没启用的 mod）。
- 每个文件第一次用到时才读，读过就记住；没有这个文件也记住，不重复找。
- 切换语言只换回退链，不重读已经读过的文件；`LocKey.Changed` 通知界面重画。
- 某个 mod 的资源重载（作者调试时）会清掉它的文本，下次用到时重读。
- ready 之前（加载器还在 Awake，不能碰游戏的本地化系统）一律按英文找。

## 入口要接的三处

```csharp
// ready（本 mod 资源载入完）
Host.LocaleReady = true;
Localization.Ready();
// 别的 mod 资源载入完 / 重载
Localization.ModLoaded(mod);
// disable
Localization.Shutdown();
```

换语言：Patches 在 ready 之后订阅 `LocalizationSettings.SelectedLocaleChanged`，转给 `Localization.LocaleChanged()`。

## 框架自己的文本放哪

打包后的 mod 文件夹里要有 `content/text/` 下的这些 json。源码里放在 `src/Localization/` 的 json 不会被读，打包时要拷过去。
