# Baker

图片处理：取景、裁切、重采样、量内容占比。只算图，不管什么时候算。

- **可以用**：Patches、TextureLoader、TextureManager
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Baker.cs` | 把来源图加工成成品（道具图、头像取景） |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Display/Raster.cs、Display/Fit.cs、Core/FitMath.cs，Display/Baker.cs 里的图片处理部分（后台循环与热键挪到 Cycle / UI）
