# Versions

版本管理：玩家存档与设置的一次性迁移。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register、Categories、Resolver、Cycle、UI、Options
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Versions.cs` | 读得懂旧的、写新的 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：（新）
