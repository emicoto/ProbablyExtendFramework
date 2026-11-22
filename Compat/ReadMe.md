# Compat

对别的 mod 的兼容。只许用 ExportApi 来写，等于框架自带的第一批“外部 mod”。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register、Categories、Resolver、Cycle、UI、Options、Versions、ExportApi
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Compat.cs` | 兼容项的登记与开关 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Compat/LewdMemeCompat.cs、Compat/ResourceAliases.cs、内置深空娘化登记表
