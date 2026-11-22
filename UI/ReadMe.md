# UI

界面：工坊、右键选图、对话框位置。

- **可以用**：PEFramework 层（`Host` / `Log` / `PackageFiles`）、Localization、Patches、TextureLoader、TextureManager、Baker、Register、Categories、Resolver、Cycle
- **不能用**：排在它后面的节点

| 文件 | 职责 |
|---|---|
| `Manager.cs` | 窗口的开关、热键、点击不穿透 |
| `DrawGUI.cs` | 绘制用的控件与皮肤 |

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：UI/*、Core/Workshop.cs、Display/DialogPlacement.cs
