# Resolver

动态的决策树：现在有什么标签、是否合法、该匹配哪个池子。不碰游戏对象，不认识 Cycle（播报用事件，Cycle 自己订阅）。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register、Categories
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Resolver.cs` | 基类：共通的决策流程；子类覆写各自的标签识别 |
| `Require.cs` | 申请：别处的判断走到这里，条件符合了，“可以给这张立绘 / 道具 / 场景提交 XX 标签了” |
| `Choice.cs` | 筛选：符合条件的标签有点多，等等，先挑一下 |
| `Apply.cs` | 应用：“这里可以应用 XX 标签啦”，催决策树落定，顺便播报给 Cycle |
| `Kinds/Portrait.cs` | 立绘 |
| `Kinds/Item.cs` | 道具 |
| `Kinds/Scene.cs` | 占位：场景 |
| `Kinds/Textline.cs` | 占位：对话文本 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/PaintRules.cs（判定部分）、Core/Wants.cs、Core/Pulse.cs、Core/When.cs、Core/RootJoin.cs、Game/DayNight.cs、Display/Plan.cs
