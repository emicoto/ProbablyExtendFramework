# Register

注册文件的读取：把 csv / json 翻成对 TextureLoader 与 Categories 的登记。

- **可以用**：Patches、TextureLoader、TextureManager、Baker
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `CsvLoader.cs` | TextureExtend.csv |
| `PackJson.cs` | TextureExtend.json（图包完整登记） |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/CsvLoader.cs、Core/PackJson.cs
