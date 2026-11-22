# Cycle

游戏内循环：什么时候问 Resolver、问完怎么贴上去。Checkpoint 是唯一的时间点来源，Counter 与 Stock 平级、各自听它。

- **可以用**：Patches、TextureLoader、TextureManager、Baker、Register、Categories、Resolver
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Checkpoint.cs` | 检测点表：每个时间点按顺序做哪些步骤 |
| `Counter/Counter.cs` | 柜台来客：登场 / 成交 / 离开 |
| `Counter/Roster.cs` | 当日访客档案：开店建档、预读图、入睡清档 |
| `Counter/Display.cs` | 建 Sprite、贴到柜台、高清渲染 |
| `Stock/Stock.cs` | 道具受管清单：开店 / 关店 / 入睡更新，存档标签的读写 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Entry.cs 里的事件订阅、Display/Counter.cs、Display/Display.cs、Display/HdRender.cs、Display/Painter.cs、Display/Retire.cs、Core/PaintRules.cs（换图与存档标签部分）、Core/Notices.cs
