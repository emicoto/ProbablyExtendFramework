# TextureManager

玩家的来源操作（选来源、逐张指定、预设）。判断这个操作该通知哪个部门、改什么，应用变更。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader
- **不能用**：排在它后面的节点（要通知它们时发事件，由它们自己订阅）

| 文件 | 职责 |
|---|---|
| `InputEvent.cs` | 玩家操作的入口：选来源、逐张指定、套预设… |
| `PathResolver.cs` | 先简单分析：这个操作到底该通知哪个部门做啥？搞清楚后应用变更，同时通知对应的部门（例如告诉 Shelves：这张立绘改用哪个位置的贴图） |
| `PresetManager.cs` | 预设的存取 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/Sources.cs（去掉多级顺序与按组指定）
