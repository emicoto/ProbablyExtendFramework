# Register

各 mod 的登记：把注册文件或代码注册翻成对 TextureLoader 与 Categories 的登记。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `CsvLoader.cs` | 读 csv 注册表 |
| `PackJson.cs` | 读 json 图包登记（PEF_package.json；旧名 TextureExtend.json 作候选） |
| `SubListner.cs` | 给不写 csv / json、直接在 mod 激活事件里用代码注册的 mod 用 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/CsvLoader.cs、Core/PackJson.cs
