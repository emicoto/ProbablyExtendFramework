# TextureLoader

图像资源的辨析、获取、注册、整合、管理。立绘与道具共用一种记录：（目标 ID，来源，差分名，标签）。

- **可以用**：Patches
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Library.cs` | 素材集中库：全部图像记录，按目标 ID / 来源 / 差分查 |
| `Resources.cs` | 图从哪读：游戏立绘表、启用中的 mod、外部文件、DLL 内嵌、本地图片 |
| `Shelf.cs` | 没启用的包：只读它的图，降为候选资源 |
| `Cache.cs` | 磁盘缓存与索引（丢了能重画，不影响存档） |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/PortraitLibrary.cs、Core/ItemArt.cs、Core/ImageKey.cs、Core/LocalImages.cs、Core/PatchPacks.cs、Core/ActiveIndex.cs、Compat/PackShelf.cs、Display/ExternalImages.cs、Display/SourceReader.cs、Display/Cache.cs
