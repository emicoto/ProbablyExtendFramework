// Claude's Note: 框架宿主的基础信息——mod 身份、版本、当前语言能不能问。不引用任何节点；所有节点都可以用它和 Log。
//   入口（PEFramework.cs）在 init 时调 Host.Init，在本 mod 资源载入完（ready）时把 LocaleReady 设为 true。
//   日志在 Log.cs（同一层）。

namespace ProbablyExtendFramework
{
    internal static class Host
    {
        internal const string ModId = "Lune.ProbablyExtendFramework";
        // Claude's Note: 和游戏给每个 mod 建的 Harmony 同名（ModLoader："mod." + ID）：游戏在 OnEnable 出错、信任名单停用、退出时的清理也会撤掉框架的补丁。
        internal const string HarmonyId = "mod." + ModId;

        internal static string Version { get; private set; } = "?";
        /// <summary>可以问当前语言了（本 mod 资源载入事件起；之前加载器还在 Awake，提前碰本地化会弄坏游戏的本地化表）。</summary>
        internal static bool LocaleReady;

        internal static void Init(ModManifest manifest)
        {
            Version = manifest.ModVersion;
        }
    }
}
