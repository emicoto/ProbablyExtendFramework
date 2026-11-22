# Dev

排错、测试、通用工具。

- **可以用**：全部节点
- **不能用**：（最顶层）

| 文件 | 职责 |
|---|---|
| `Helper.cs` | 出错记录与耗时记录：订阅 PEFramework 层的 `Log`，同一处同一种错只写一次日志、之后只累加；出汇总报告 |
| `Test.cs` | 测试工具 |
| `Tool.cs` | 通用工具 |

各节点只往 `Log` 里写（`Log.Error` / `Log.Took`），不直接用 Helper：Helper 排在最后，底层用它会反过来依赖。

**旧代码来源**（`_archive/src-1.0.0rc12-pre-restructure-20261120`）：UI/DevPanel.cs、UI/Probe.cs、Game/Health.cs
