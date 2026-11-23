// Dev › Helper —— 运行中的出错记录与耗时记录（记账员）。各节点只管往 Log 里写，这里在顶层订阅、记账、出报告。
//   需求：后台循环、每帧组件、整店重算这些地方，一处出错不能连累别处（各自兜住），但错了必须看得见、说得清。
//   做法：同一处、同一条错误信息只写一次日志，之后只累加次数；换了一种错会再写一次（两种错交替出现也各只写一次）。
//   调试面板“接触面自检”末尾列出全部：哪一处、什么错、出了几次。各处不要自己数次数压日志。
//   （从 PEFramework/Health.cs 搬来：Health 在最底层就得被所有节点用，和“Dev 排在最后”冲突，所以拆成 Log 写 + Helper 记。）
using System.Collections.Generic;
using System.Text;

namespace PEFramework
{
    internal static class Helper
    {
        // ── 安装（入口在 enable 时调；越早装，漏记的越少） ──
        internal static void Install()
        {
            Log.ErrorRecorder = RecordError;
            Log.SlowRecorder = RecordSlow;
        }

        internal static void Uninstall()
        {
            if (Log.ErrorRecorder == RecordError) Log.ErrorRecorder = null;
            if (Log.SlowRecorder == RecordSlow) Log.SlowRecorder = null;
        }

        internal static void Clear() { issues.Clear(); kinds.Clear(); costs.Clear(); }

        // ── 出错记录 ──
        private sealed class Issue { internal string where, message; internal int count; }
        private static readonly Dictionary<string, Issue> issues = new Dictionary<string, Issue>();
        private static readonly Dictionary<string, int> kinds = new Dictionary<string, int>();   // 每一处出过几种不同的错
        // 同一处最多分开记这么多种错误信息，再多的并成一条“其它”（次数照记）。
        // 这是内存上限，不是容错上限：信息里带着物品名之类会变的内容时，不让这张表跟着无限长。
        private const int KindsPerPlace = 8;

        // 返回 true = 第一次见，Log 写进日志
        private static bool RecordError(string where, string message)
        {
            string key = where + "\n" + message;
            if (issues.TryGetValue(key, out Issue i)) { 
                i.count++; return false; 
            }

            kinds.TryGetValue(where, out int n);

            if (n >= KindsPerPlace)
            {
                key = where + "\n";
                if (issues.TryGetValue(key, out i)) { 
                    i.count++; return false; 
                }
                message = "(more kinds of error at this place; latest: " + message + ")";
            }
            else kinds[where] = n + 1;

            issues[key] = new Issue { where = where, message = message, count = 1 };

            return true;
        }

        // ── 耗时记录：每处记次数、最长一次、总时长；每处头几次写进日志，之后只累加 ──
        private const int LogFirst = 3;
        private sealed class Cost { internal int count; internal float worst, total; }
        private static readonly Dictionary<string, Cost> costs = new Dictionary<string, Cost>();

        private static bool RecordSlow(string what, float ms)
        {
            if (!costs.TryGetValue(what, out Cost c)) costs[what] = c = new Cost();
            c.count++; c.total += ms;
            if (ms > c.worst) c.worst = ms;
            return c.count <= LogFirst;
        }

        // ── 报告 ──
        private static string Costs()
        {
            string head = "slow steps (over " + Log.SlowMs.ToString("0") + " ms on the main thread):";
            if (costs.Count == 0) return head + " none";
            var b = new StringBuilder(head);
            foreach (KeyValuePair<string, Cost> kv in costs)
                b.Append("\n  · ").Append(kv.Key).Append("  ×").Append(kv.Value.count).Append("  worst ").Append(kv.Value.worst.ToString("0")).Append(" ms  total ").Append(kv.Value.total.ToString("0")).Append(" ms");
            return b.ToString();
        }

        /// <summary>出错与耗时的汇总（调试面板“接触面自检”接在 Patches.Report 后面）。</summary>
        internal static string Summary()
        {
            if (issues.Count == 0) return "runtime errors: none\n" + Costs();
            var b = new StringBuilder(Costs() + "\nruntime errors:");
            foreach (KeyValuePair<string, Issue> kv in issues)
                b.Append("\n  × ").Append(kv.Value.where).Append("  ×").Append(kv.Value.count).Append("  → ").Append(kv.Value.message);
            return b.ToString();
        }
    }
}
