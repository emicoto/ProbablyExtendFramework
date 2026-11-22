// Probably Extend Framework 入口。只接生命周期，不含任何业务逻辑：init → enable → ready → disable。
// 各节点的安装 / 卸载顺序以后写在这里的一张表里（按 ReadMe.md 的依赖顺序，从底到顶装，从顶到底卸）。
// Claude's Note: 补丁不再各自 RegistPatch：C# 的类在被用到之前不会运行，自注册的代码永远等不到执行。
//   改成 Patches/PatchTable.cs 两张表（接口表 + 功能表），这里只叫 Patches 按表装、按表结算。
using System;

namespace ProbablyExtendFramework
{
    public sealed class PEFramework : IMod
    {
        public const string ModId = Host.ModId;

        private static Action ready;

        public static bool IsReady { get; private set; }
        internal static string Version => Host.Version;
        // Claude's Note: 防重复调用（退出游戏与信任名单停用都会调 OnDisable）。游戏开关 mod 要重启，同一次运行里 OnEnable 只来一次，不需要"停用后再启用"的补 ready。
        private bool enabled;

        /// <summary>框架启动完毕（本 mod 的资源载入完成之后）。已经就绪时订阅会立刻被调用一次。</summary>
        public static event Action OnReady
        {
            add { ready += value; if (IsReady) CallReady(value); }
            remove { ready -= value; }
        }

        // init：框架初始化（游戏载入本 mod 时）
        public void Init(ModManifest manifest)
        {
            Host.Init(manifest);
            Log.Init(manifest);
        }

        // enable：mod 激活
        public void OnEnable()
        {
            if (enabled) return;
            enabled = true;
            // Claude's Note: 先占插槽再装：装上的那一刻事件就可能来
            Helper.Install();               // Claude's Note: 记账员最先装，后面装不上的补丁也记得到
            Events.ModAssetsLoaded = AssetsLoaded;
            Patches.Install();
        }

        // disable：mod 取消（从顶到底卸）
        public void OnDisable()
        {
            if (!enabled) return;
            enabled = false;
            IsReady = false;
            Patches.Uninstall();            // 退订事件、撤补丁、清空插槽
            Localization.Shutdown();
            PackageFiles.Clear();
            Host.LocaleReady = false;
            Helper.Uninstall();
        }

        // Claude's Note: 每个 mod 的资源载入完都会来一次。本 mod 的那一次 = ready；ready 之后再来的（别的 mod 晚到、作者重载资源）补读它的文本。
        private static void AssetsLoaded(LoadedMod mod)
        {
            if (mod?.Manifest == null) return;
            if (mod.Manifest.ID == ModId && !IsReady) { Ready(); return; }
            if (IsReady) Localization.ModLoaded(mod);
        }

        // ready：告诉游戏系统与其他 mod，框架启动完毕
        // Claude's Note: 之前先做两件事——① 补装 ready 才能装的接口，结算功能表（哪些功能开着）；② 把各 mod 登记的文本读进内存。
        private static void Ready()
        {
            if (IsReady) return;
            Host.LocaleReady = true;

            Patches.InstallLate();
            Patches.Resolve();
            if (Patches.On(Feature.LocaleFollow)) Events.LocaleChanged = Localization.LocaleChanged;

            Localization.Ready();

            IsReady = true;
            Confirm();
            Delegate[] listeners = ready?.GetInvocationList();
            if (listeners == null) return;
            foreach (Delegate d in listeners) CallReady((Action)d);
        }

        // Claude's Note: 逐个调用、各自兜住，记进 Log，不连累别的监听者（晚订阅时的当场补调也走这里）
        private static void CallReady(Action listener)
        {
            if (listener == null) return;
            try { listener(); }
            catch (Exception ex) { Log.Error("OnReady listener " + listener.Method.DeclaringType?.FullName, ex); }
        }

        // Claude's Note: 启动确认：一行版本 + 接触面摘要；有功能关着再列一行。文本在 content/text/system_<语言>.json。
        private static void Confirm()
        {
            Log.Info(Localization.Get(ModId, "system", "boot.ready", new object[] { Version, Patches.Brief() }));
            var off = Patches.FeaturesOff();
            if (off.Count > 0) Log.Warn(Localization.Get(ModId, "system", "boot.featuresOff", new object[] { string.Join(", ", off) }));
        }
    }
}
