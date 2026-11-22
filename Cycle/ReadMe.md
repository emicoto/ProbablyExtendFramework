# Cycle

游戏内循环：什么时候问 Resolver、问完怎么贴上去。Checkpoint 是唯一的时间点来源，Counter 与 Stock 平级、各自听它。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register、Categories、Resolver
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Checkpoint.cs` | 检测点表：每个时间点按顺序做哪些步骤 |
| `Counter/VisitorList.cs` | 当日来客名单 |
| `Counter/Display.cs` | 建 Sprite、贴到柜台、高清渲染；趁空隙逐帧预制要显示的图 |
| `Stock/Stocks.cs` | 道具受管清单：开店 / 关店 / 入睡更新，存档标签的读写 |

## 来客名单的时序

游戏在开店那一刻、同一帧里依次做完：生成来客（`OnGenerateCustomer` 五档，游戏和各 mod 都在这里加人）→ `OnShutterOpenedEarly` → `OnShutterOpenedLate`。

| 时间点 | VisitorList | Display |
|---|---|---|
| 读档（`OnGameLoadedLate`） | 记下存档里已经排着的客人 | Baker.PreCache 预制他们的图 |
| 生成来客最后一档（`OnGenerateCustomerVeryLate`） | 拿到游戏和各 mod 加完人的名单，只挑新增的 | 新增的逐帧预制 |
| 开店之后（`OnShutterOpenedLate`） | 再刷新一次，补上在开店事件里才加人的 mod | 同上 |
| 换客人（`GetNextClient`） | 对照名单：名单里没有的（玩家操作后临时塞的），当场补上 | 当场做这一张 |
| 客人说话时 | — | 常规差分（来访 / 离开 / 交易）已预制好，立刻换；非常规的在 mod 发 Require / Apply 时赶紧处理塞进去 |
| 入睡 | 清空 | 放掉预制的图 |

> `OnGenerateCustomerVeryEarly` 不用：那一档在游戏加人**之前**，名单几乎是空的（见 StoreClientManager.GenerateClient）。

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Entry.cs 里的事件订阅、Display/Counter.cs、Display/Display.cs、Display/HdRender.cs、Display/Painter.cs、Display/Retire.cs、Core/PaintRules.cs（换图与存档标签部分）、Core/Notices.cs
