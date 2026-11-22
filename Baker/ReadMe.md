# Baker

图片加工：切图、后期、读存档时的预制。只算图，不管什么时候算（什么时候算由调用方定）。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Cutter.cs` | 切图。同一套逻辑，范围不同：照片道具 → 裁掉透明区；头像 → 取胸部以上；角色道具 → 裁边后整张按进正方形 |
| `AfterFX.cs` | 简单后期，例如通缉名单：去色后再染一层旧纸色（黄灰棕） |
| `PreCache.cs` | 只在加载存档时跑：把需要的图先做好 |

开店后往客人身上塞图不走 PreCache，由 Cycle 喊 Display（资源路径 Shelves 早就记好了）。

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Display/Raster.cs、Display/Fit.cs、Core/FitMath.cs，Display/Baker.cs 里的图片处理部分（后台循环与热键挪到 Cycle / UI）、Display/Cache.cs
