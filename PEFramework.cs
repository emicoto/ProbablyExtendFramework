// Probably Extend Framework 入口。只接生命周期，不含任何业务逻辑：init → enable → ready → disable。
// 各节点的安装 / 卸载顺序以后写在这里的一张表里（按 ReadMe.md 的依赖顺序，从底到顶装，从顶到底卸）。
using System;

namespace ProbablyExtendFramework
{
    public sealed class PEFramework : IMod
    {
        public const string ModId = "Lune.ProbablyExtendFramework";

        private static Action PatchInstall = null; // 在Patches那边统一加进来
        private static Action PatchUninstall = null;
        private static Action ready;

        public static void RegistPatch(Action install, Action uninstall)
        {
            PatchInstall += install;
            PatchUninstall += uninstall;
        }

        private static void InstallPatches()
        {
            if (PatchInstall == null) return;
            foreach(Action handler in PatchInstall.GetInvocationList())
            {
                try
                {
                    handler();
                }
                catch(Exception ex)
                {
                    ModLog.Warning($" 补丁安装失败: {ex.Message}");
                }
            }
        }

        public static bool IsReady { get; private set; }
        internal static string Version { get; private set; } = "?";
        private bool enabled;

        /// <summary>框架启动完毕（本 mod 的资源载入完成之后）。已经就绪时订阅会立刻被调用一次。</summary>
        public static event Action OnReady
        {
            add { ready += value; if (IsReady) value?.Invoke(); }
            remove { ready -= value; }
        }

        // init：框架初始化（游戏载入本 mod 时）
        public void Init(ModManifest manifest)
        {
            Version = manifest.ModVersion;
        }

        // enable：mod 激活
        public void OnEnable()
        {
            if (enabled) return;
            enabled = true;
            PatchInstall?.Invoke();
        }

        // disable：mod 取消
        public void OnDisable()
        {
            if (!enabled) return;
            enabled = false;
            PatchUninstall?.Invoke();
            IsReady = false;
        }

        // ready：告诉游戏系统与其他 mod，框架启动完毕
        private static void AssetsLoaded(LoadedMod mod)
        {
            if (mod?.Manifest == null || mod.Manifest.ID != ModId || IsReady) return;
            IsReady = true;
            Delegate[] listeners = ready?.GetInvocationList();
            if (listeners == null) return;
            foreach (Delegate d in listeners)
            {
                try { ((Action)d)(); }
                catch (Exception ex) { UnityEngine.Debug.LogWarning("[PEF] OnReady listener failed: " + ex.Message); }
            }
        }
    }
}
