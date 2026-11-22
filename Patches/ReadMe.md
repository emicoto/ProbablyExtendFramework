# Patches

游戏接触面：框架对游戏打的每个补丁、读的每处游戏内部都登记在这里。游戏更新后只需要对这一处。

- **可以用**：PEFramework 层（`Host` / `Log`）、Localization（都和入口同一层）
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `PatchTable.cs` | **两张表**：接口表（每个补丁 / 事件 / 读数一行）+ 功能表（每个功能要哪些接口、依赖哪些功能） |
| `Patches.cs` | 安装器：按接口表逐行装 / 撤，ready 前结算功能表；`On(功能)`、`Brief`、`Report` |
| `Hooks.cs` | 补丁体与插槽：补丁体只转给插槽，异常兜住写进 `Log` |
| `Events.cs` | 游戏事件的转发与插槽：每个事件只订阅一次，插槽只有一个主人 |

**怎么用**：上层在自己的安装步骤里先问 `Patches.On(Feature.X)`，开着才往 `Hooks` / `Events` 的插槽里填处理函数。插槽空着 = 补丁体直接放行原版。

**加一个接触点**：接口表加一行 → `Hooks` / `Events` 加一个转发方法和插槽 → 写进用到它的那一行功能。功能的依赖只能写排在它前面的功能。

**时序**：enable 装接口表里不带 late 的行；ready（本 mod 资源载入完）补装 late 行（本地化事件），接着结算功能表；disable 全部撤掉、清空插槽。

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Game/Ports.cs、Game/Originals.cs、Game/Items.cs、Game/ItemDefs.cs、Game/GameState.cs，以及散在各处的 Ports.Patch 调用
