# Patches

游戏接触面：框架对游戏打的每个补丁、读的每处游戏内部都登记在这里。游戏更新后只需要对这一处。

- **可以用**：（无：最底层）
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Patches.cs` | 补丁与读数接口的登记、逐个安装、自检报告 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Game/Ports.cs、Game/Originals.cs、Game/Items.cs、Game/ItemDefs.cs、Game/GameState.cs，以及散在各处的 Ports.Patch 调用
