// Claude's Note: 框架宿主的基础服务——mod 身份、日志、当前语言能不能问。不引用任何节点；所有节点都可以用它和 Health。
//   入口（PEFramework.cs）在 init 时调 Host.Init，在本 mod 资源载入完（ready）时把 LocaleReady 设为 true。
using System;

namespace ProbablyExtendFramework
{
    internal static class Host
    {
        internal const string ModId = "Lune.ProbablyExtendFramework";

        internal static string Version { get; private set; } = "?";
        /// <summary>可以问当前语言了（本 mod 资源载入事件起；之前加载器还在 Awake，提前碰本地化会弄坏游戏的本地化表）。</summary>
        internal static bool LocaleReady;
        /// <summary>每写一行日志通知一次（调试面板据此留底；宿主不认识调试面板）。</summary>
        internal static event Action<string> Logged;

        private static ModLog log;

        internal static void Init(ModManifest manifest)
        {
            log = new ModLog(manifest);
            Version = manifest.ModVersion;
        }

        internal static void Info(string message) { log?.Log(message); Logged?.Invoke(message); }
        internal static void Warn(string message) { log?.Warning(message); Logged?.Invoke("! " + message); }
    }
}
