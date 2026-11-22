# TextureManager

用户的来源操作（主来源、逐张指定、预设），处理完写成一份“来源记忆”。Resolver 只读这份记忆。

- **可以用**：Patches、TextureLoader
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `TextureManager.cs` | 来源记忆的读写；用户操作的入口 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/Sources.cs（去掉多级顺序与按组指定）
