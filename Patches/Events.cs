// Claude's Note: Patches › Events —— 游戏官方事件（ModHook 等）的转发与插槽。订阅登记在 PatchTable。
//   · 框架对每个用到的游戏事件只订阅一次，转给一个插槽。插槽只有一个主人：
//       ModAssetsLoaded、LocaleChanged → PEFramework（入口）；时间点类、CustomersGenerated → Cycle/Checkpoint。
//     先后顺序由主人自己按表排，不靠“谁先订阅谁先跑”。
//   · 处理函数抛出的异常在这里兜住记进 Log（带上接口名，调试面板"接触面自检"看得到）。
//     游戏的 ModHook.SafeInvoke 本来就逐个兜住每个订阅者，别的 mod 不会被连累；这层 try 只为了记账。
//   · 转发方法是 internal：PatchTable 要用它们订阅。上层不要直接调它们。
using System;

namespace ProbablyExtendFramework
{
    internal static class Events
    {
        // ── 插槽 ──
        internal static Action<LoadedMod> ModAssetsLoaded;        // 每个 mod 的资源载入完（含本 mod 自己）
        internal static Action LocaleChanged;                     // 玩家换了游戏语言（ready 之后才订阅）
        internal static Action GameLoadedInit, GameLoadedNormal, GameLoadedLate;   // 读档：开始 / 物品还原 / 读完
        internal static Action ShutterOpened, ShutterClosed;      // 开店 / 关店（Late 档：别的 mod 在 Early 档写的存档位这里读得到）
        internal static Action GoingSleepEarly, GoingSleepLate;   // 入睡：结算前 / 结算后
        internal static Action WakingUp;                          // 起床
        internal static Action NightlyServices;                   // 过夜服务处理完
        internal static Action<StoreClientManager> CustomersGenerated;   // 当天来客名单排好（开店时，生成的最后一档）

        /// <summary>停用时清空全部插槽（订阅本身由 Patches.Uninstall 退）。</summary>
        internal static void Clear()
        {
            ModAssetsLoaded = null; CustomersGenerated = null; LocaleChanged = null;
            GameLoadedInit = GameLoadedNormal = GameLoadedLate = ShutterOpened = ShutterClosed = GoingSleepEarly = GoingSleepLate = WakingUp = NightlyServices = null;
        }

        // ── 转发：只转给插槽 ──
        private static void Run(string port, Action slot)
        {
            if (slot == null) return;
            try { slot(); }
            catch (Exception ex) { Log.Error("event " + port, ex); }
        }

        internal static void OnModAssetsLoaded(LoadedMod mod)
        {
            try { ModAssetsLoaded?.Invoke(mod); }
            catch (Exception ex) { Log.Error("event " + PatchTable.AssetsLoaded, ex); }
        }

        internal static void OnCustomersGenerated(StoreClientManager manager)
        {
            try { CustomersGenerated?.Invoke(manager); }
            catch (Exception ex) { Log.Error("event " + PatchTable.CustomersGenerated, ex); }
        }

        internal static void OnLocaleChanged(UnityEngine.Localization.Locale locale) { Run(PatchTable.LocaleChanged, LocaleChanged); }
        internal static void OnGameLoadedInit() { Run(PatchTable.GameLoadedInit, GameLoadedInit); }
        internal static void OnGameLoadedNormal() { Run(PatchTable.GameLoadedNormal, GameLoadedNormal); }
        internal static void OnGameLoadedLate() { Run(PatchTable.GameLoadedLate, GameLoadedLate); }
        internal static void OnShutterOpened() { Run(PatchTable.ShutterOpened, ShutterOpened); }
        internal static void OnShutterClosed() { Run(PatchTable.ShutterClosed, ShutterClosed); }
        internal static void OnGoingSleepEarly() { Run(PatchTable.GoingSleepEarly, GoingSleepEarly); }
        internal static void OnGoingSleepLate() { Run(PatchTable.GoingSleepLate, GoingSleepLate); }
        internal static void OnWakingUp() { Run(PatchTable.WakingUp, WakingUp); }
        internal static void OnNightlyServices() { Run(PatchTable.NightlyServices, NightlyServices); }
    }
}
