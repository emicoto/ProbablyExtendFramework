# Categories

静态的标签表：这些东西本来该有什么标签 + mod 注册了什么 + 玩家手动加了什么，汇总后供系统读取。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Manager.cs` | 管理与判断逻辑 |
| `Libs/Tags.cs` | 标签与标签组 |
| `Libs/Portrait.cs` | 立绘的天生标签（派系 / 性别 / 职业…）与立绘池 |
| `Libs/Items.cs` | 道具的天生标签（默认分类 / 标识性标签 / 扩展标签） |
| `Libs/Scene.cs` | 占位：场景 |
| `Libs/Textline.cs` | 占位：对话文本 |

Libs 里只做三件事：初始化到内存、从注册表里加载、分类规划。判断都在 Manager。

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/TagSystem/*、Core/VariantTags.cs、Core/PortraitPools.cs、Core/Labels.cs
