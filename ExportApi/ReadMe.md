# ExportApi

对外接口。现行接口一件事一种写法；旧接口只做一行转发并标记过时。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register、Categories、Resolver、Cycle、UI、Options、Versions
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Api.cs` | 现行对外接口 |
| `Legacy.cs` | 旧接口 → 现行接口的映射转发 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/PainterApi.cs 与各文件里 Painter 的 public 部分
