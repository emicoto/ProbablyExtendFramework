# Resolver

动态的裁决：现在有什么标签、是否合法、该匹配哪个池子、最后用哪张图。只回答，不碰游戏对象，不认识 Cycle。

- **可以用**：Patches、TextureLoader、TextureManager、Baker、Register、Categories
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Resolver.cs` | 基类：共通的决策流程；子类覆写各自的标签识别 |
| `Decide.cs` | 分层判定：手动锁定 > 单件临时标签 > 意向 > 条件标签 > 环境标签 |
| `Want.cs` | 意向与旗标（存档位），含对全部道具生效的意向标签 |
| `Weight.cs` | 权重计数：给 Decide 排先后 |
| `Plan.cs` | 显示裁决：用哪个来源（读来源记忆）、多大、走哪条渲染路 |
| `Kinds/Portrait.cs` | 立绘 |
| `Kinds/Item.cs` | 道具 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/PaintRules.cs（判定部分）、Core/Wants.cs、Core/Pulse.cs、Core/When.cs、Core/RootJoin.cs、Game/DayNight.cs、Display/Plan.cs
