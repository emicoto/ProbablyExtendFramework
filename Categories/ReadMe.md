# Categories

静态的标签表：这些东西本来该有什么标签 + mod 注册了什么 + 玩家手动加了什么，汇总后供系统读取。

- **可以用**：Patches、TextureLoader、TextureManager、Baker、Register
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `TagsLib.cs` | 标签与标签组的定义、注册、层级 |
| `PortraitGroup.cs` | 立绘的天生标签（派系 / 性别 / 职业…）与立绘池 |
| `ItemGroup.cs` | 道具的天生标签（默认分类 / 标识性标签 / 扩展标签） |
| `SceneLib.cs` | 占位：场景 |
| `TextLib.cs` | 占位：对话文本 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：Core/TagSystem/*、Core/VariantTags.cs、Core/PortraitPools.cs、Core/Labels.cs
