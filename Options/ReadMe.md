# Options

可配置项：定义、读取、变更通知。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register、Categories、Resolver、Cycle、UI
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Options.cs` | 配置项表 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Entry.cs 的 DefineConfig、UI/ConfigNumbers.cs
