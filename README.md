# Probably Extend Framework — src

核心使命：

内容扩展 -- 给立绘池、道具贴图、探索场景与游戏事件、对话文本，一个统一的无代码或轻量代码的解决方案。

当前优先支持：立绘扩展与道具扩展 （看旧版本 TextureExtend）
等待完成：场景扩展与文本扩展

## 结构（Lune 2026-11-20 定稿，11-22 修订）

```
PEFramework.cs    { init, enable, ready, disable }  入口：只接生命周期
PEFramework/      { Host, Log, PackageFiles }        和入口同一层：mod 身份、写日志、各 mod 的注册文件
Localization/     { LocKey, TextBook, Localization } 和入口同一层：文本本地化
Patches/          { PatchTable, Patches, Hooks, Events }  游戏接触面
TextureLoader/    { Collector, ResourcesSpliter, TextureShelves }
TextureManager/   { InputEvent, PathResolver, PresetManager }
Baker/            { Cutter, AfterFX, PreCache }
Register/         { CsvLoader, PackJson, SubListner }
Categories/       { Manager, Libs/{ Tags, Portrait, Items, Scene, Textline } }
Resolver/         { Require, Choice, Apply } + Kinds/{ Portrait, Item, Scene, Textline }
Cycle/            { Checkpoint, Counter/{ VisitorList, Display }, Stock/{ Stocks } }
UI/               { Manager, DrawGUI }
Options/
Versions/         存档与设置的一次性迁移
ExportApi/        { Api 现行接口, Legacy 旧接口转发 }
Compat/           只用 ExportApi 写
Dev/              { Helper, Test, Tool }  排错工具（出错与耗时记录）、测试工具、通用工具
```

## 各节点一句话

| 节点 | 管什么 |
|---|---|
| PEFramework | 生命周期；`Log` 是所有节点写日志的唯一入口；`PackageFiles` 读各 mod 根目录的 `PEF_package.json`（旧名 `TextureExtend.json` 作候选） |
| Localization | 各 mod 自己文件夹 `content/text/<字段>_<语言>.json` 的文本；`LocKey.Get(字段, 键路径)` |
| Patches | 对游戏的全部接触：接口表（补丁 / 事件 / 读数）+ 功能表（功能要哪些接口、依赖哪些功能） |
| TextureLoader | 资产的登记与分类，只做数据，不缓存图片。全部资产信息都问 TextureShelves |
| TextureManager | 玩家的来源操作：判断该通知哪个部门、应用变更 |
| Baker | 切图（照片道具 / 头像 / 角色道具）、简单后期（通缉名单的旧纸色）、读档时预制 |
| Register | 把 csv / json / 代码注册翻成对 TextureLoader 与 Categories 的登记 |
| Categories | 静态标签表：本来该有 + mod 注册 + 玩家手动加 |
| Resolver | 动态决策树：申请（Require）→ 筛选（Choice）→ 应用（Apply） |
| Cycle | 游戏内循环：时间点、当日来客名单、柜台显示、道具受管清单 |
| UI / Options / Versions | 界面、配置项、存档与设置迁移 |
| ExportApi / Compat | 对外接口与旧接口转发；对别的 mod 的兼容（只用 ExportApi 写） |
| Dev | 出错与耗时的记账、测试、通用工具 |

## 主要流程

**启动**
1. init：`Host` / `Log` 记下身份与日志。
2. enable：装上记账员（Dev/Helper），按 Patches 的接口表装补丁与游戏事件。
3. ready（本 mod 资源载入完）：补装 ready 才能装的接口（换语言事件）→ 结算功能表 → 把各 mod 登记的文本读进内存 → 启动确认日志 → 通知 `OnReady` 的订阅者。
4. disable：从顶到底卸。

**资源**：标题界面阶段就能拿到全部资产的数据信息 → Collector 登记 → ResourcesSpliter 按来源 mod 分类（立绘 / 道具 / 场景 / 文字）→ 通知 TextureShelves 上架 → Shelves 通知要干活的系统。

**玩家操作**：InputEvent 接收 → PathResolver 判断该通知谁、应用变更 → 通知对应部门（例如告诉 Shelves 这张立绘改用哪个位置的贴图）。

**标签**：别处的判断走到条件符合 → Require 申请标签 → 符合的太多时 Choice 筛选 → Apply 落定并播报给 Cycle。

**柜台来客**（详见 `Cycle/ReadMe.md`）

| 时间点 | 做什么 |
|---|---|
| 读档 | 记下已经排着的客人，PreCache 预制他们的图 |
| 生成来客最后一档 | 取游戏和各 mod 加完人的名单，新增的逐帧预制 |
| 开店之后 | 再刷新一次名单 |
| 换客人 | 对照名单，没有的当场补 |
| 客人说话时 | 常规差分（来访 / 离开 / 交易）立刻换；非常规的在 mod 发 Require / Apply 时现做 |

## 规则

- **依赖单向**：按上面的顺序，后面的节点可以用前面的，前面的不能用后面的。和入口同一层的（PEFramework/、Localization/）所有节点都可以用。每个文件夹的 ReadMe.md 写明它能用谁。
- **要通知后面的节点，用事件**：前面的节点公开一个事件或插槽，后面的节点自己订阅（Resolver 播报给 Cycle、PathResolver 通知后面的部门、Patches 的插槽都是这样）。
- **Resolver 只回答、不动手**：它不碰游戏对象，也不认识 Cycle。什么时候问、问完怎么贴，是 Cycle 的事。
- **Categories 静态，Resolver 动态**：前者是“本来该有 + mod 注册 + 玩家手动加”汇总成的表；后者是“现在有什么标签、是否合法、匹配哪个池子”。
- **资产信息只问 TextureShelves**；玩家的来源变更由 TextureManager 处理后通知它。
- **TextureLoader 不缓存图片**；预制图片只在读档（Baker/PreCache）和开店后的空隙（Cycle/Display）。
- **对游戏的每一处接触都登记在 Patches**：上层先问 `Patches.On(Feature.X)`，开着才往插槽里填处理函数。
- **日志只写进 `Log`**：出错 `Log.Error`、耗时 `Log.Took`。记账、统计、报告是 Dev/Helper 的事，各处不要自己数次数压日志。
- **显示给玩家的文字都走 Localization**，不写死在代码里。
- 命名空间统一为 `ProbablyExtendFramework`；文件夹 = 节点。
- 命名：驼峰；文件名照结构图，类名在全局撞名时加后缀（如 `UI/Manager.cs` → `UiManager`，`Categories/Libs/Portrait.cs` → `PortraitLib`，`Resolver/Kinds/Portrait.cs` → `PortraitResolver`）。

旧源码在 `_archive/src-1.0.0rc12-pre-restructure-20261120`，各节点 ReadMe.md 里列了对应的旧文件。
