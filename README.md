# Probably Extend Framework — src

核心使命：

内容扩展 -- 给立绘池、道具贴图、探索场景与游戏事件、对话文本，一个统一的无代码或轻量代码的解决方案。

当前优先支持：立绘扩展与道具扩展 （看旧版本 TextureExtend）
等待完成：场景扩展与文本扩展

## 结构（Lune 2026-11-20 定稿）

```
PEFramework.cs    { init, enable, ready, disable }
Patches/          游戏接触面（最底层）
TextureLoader/    { Library, Resources, Shelf, Cache }
TextureManager/   用户的来源操作 → 来源记忆
Baker/            图片处理
Register/         { CsvLoader, PackJson }
Categories/       { TagsLib, PortraitGroup, ItemGroup, SceneLib, TextLib }
Resolver/         { Decide, Want, Weight, Plan } + Kinds/{ Portrait, Item }（Scene / Textline 占位）
Cycle/            { Checkpoint, Counter/{ Counter, Roster, Display }, Stock/{ Stock } }
UI/               { Manager, DrawGUI }
Options/
Versions/         存档与设置的一次性迁移
ExportApi/        { Api 现行接口, Legacy 旧接口转发 }
Compat/           只用 ExportApi 写
Dev/
```

## 规则

- **依赖单向**：按上面的顺序，后面的节点可以用前面的，前面的不能用后面的。每个文件夹的 ReadMe.md 写明它能用谁。
- **Resolver 只回答、不动手**：它不碰游戏对象，也不认识 Cycle。什么时候问、问完怎么贴，是 Cycle 的事。
- **Categories 静态，Resolver 动态**：前者是“本来该有 + mod 注册 + 玩家手动加”汇总成的表；后者是“现在有什么标签、是否合法、匹配哪个池子”。
- **来源**：TextureManager 写来源记忆，Resolver 只读。
- **对游戏的每一处接触都登记在 Patches**。
- 命名空间统一为 `ProbablyExtendFramework`；文件夹 = 节点。

旧源码在 `_archive/src-1.0.0rc12-pre-restructure-20261120`，各节点 ReadMe.md 里列了对应的旧文件。
