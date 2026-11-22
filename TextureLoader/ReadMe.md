# TextureLoader

资产的登记处。只做数据上的登记与分类，不缓存图片。游戏在标题界面阶段就能拿到全部资产的数据信息（探针已证实），所以这一层在标题界面就把全部 mod 的资产登记完。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Collector.cs` | 收集：把各 mod（含没启用的、DLL 内嵌的）里的资产数据登记下来 |
| `ResourcesSpliter.cs` | 按来源 mod 做后处理、分门别类：哪些是立绘 / 道具 / 场景 / 文字，每个包里都有啥。分好后通知 Shelves |
| `TextureShelves.cs` | 全部资产的大管家：记好、存好。谁要资产信息（有什么、在哪个位置），都问 Shelves |

**流程**：Collector 登记 → ResourcesSpliter 分类 → 通知 TextureShelves 上架 → Shelves 再通知要干活的系统。

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/PortraitLibrary.cs、Core/ItemArt.cs、Core/ImageKey.cs、Core/LocalImages.cs、Core/PatchPacks.cs、Core/ActiveIndex.cs、Compat/PackShelf.cs、Display/ExternalImages.cs、Display/SourceReader.cs（磁盘缓存 Display/Cache.cs 不再归这里）
