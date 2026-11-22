// Claude's Note: Patches › Hooks —— 全部 Harmony 补丁体与它们的插槽。登记（目标、哪个补丁体）在 PatchTable。
//   · 补丁体只做一件事：把调用转给插槽（一个委托字段）。谁要用这个点，在自己的安装步骤里先问 Patches.On(功能)，开着才填插槽。
//   · 插槽空着 = 没人用，补丁体直接放行。处理函数抛出的异常在这里兜住记进 Log，绝不进游戏流程。
//   · 补丁体的参数名是 Harmony 按名字对原方法参数用的（key、prefix、cap、item、gameItem…），不能随手改。
//   · 补丁体是 internal：PatchTable 要写 nameof(Hooks.方法)。上层不要直接调它们。
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProbablyExtendFramework
{
    internal static class Hooks
    {
        // ── 插槽 ──
        internal delegate bool SpriteBefore(SpriteDict dict, string key, ref Sprite result);   // 返回 false = 结果已给出，不走原版
        internal delegate void SpriteAfter(string key, ref Sprite result);
        internal delegate void PoolAfter(string prefix, int cap, ref List<string> result);

        internal static SpriteBefore BeforeGetSprite;
        internal static SpriteAfter AfterGetSprite;
        internal static PoolAfter AfterGetPool;
        internal static Action<PlayerStore> BeforeClientArrive, BeforeClientLeave;
        internal static Action<GameItem> BeforeSell, BeforeBuy, AfterBuy;
        internal static Action AfterSell;
        internal static Action AfterDialogShown, AfterDialogNormal, AfterDialogEnd;
        internal static Action<ItemContextHandler, ISet<KeyCode>> OnContextPress, OnContextRelease;
        internal static Action<ItemContextHandler> OnContextUpdate;
        internal static Action OnContextReset;
        internal static Action<GameItem, string, string[]> OnLooksCyclable;
        internal static Action<LoadedMod, CustomUIWindow> OnConfigOpened;

        /// <summary>停用时清空全部插槽（补丁本身由 Patches.Uninstall 撤）。</summary>
        internal static void Clear()
        {
            BeforeGetSprite = null; AfterGetSprite = null; AfterGetPool = null;
            BeforeClientArrive = BeforeClientLeave = null;
            BeforeSell = BeforeBuy = AfterBuy = null;
            AfterSell = AfterDialogShown = AfterDialogNormal = AfterDialogEnd = OnContextReset = null;
            OnContextPress = OnContextRelease = null;
            OnContextUpdate = null; OnLooksCyclable = null; OnConfigOpened = null;
        }

        private static void Failed(string name, Exception ex) { Log.Error("hook " + name, ex); }

        // ── 补丁体：只转给插槽 ──

        internal static bool GetSpritePrefix(SpriteDict __instance, string key, ref Sprite __result)
        {
            try { SpriteBefore h = BeforeGetSprite; return h == null || h(__instance, key, ref __result); }
            catch (Exception ex) { Failed(PatchTable.GetSprite, ex); return true; }
        }

        internal static void GetSpritePostfix(string key, ref Sprite __result)
        {
            try { AfterGetSprite?.Invoke(key, ref __result); }
            catch (Exception ex) { Failed(PatchTable.GetSprite, ex); }
        }

        internal static void GetPoolPostfix(string prefix, int cap, ref List<string> __result)
        {
            try { AfterGetPool?.Invoke(prefix, cap, ref __result); }
            catch (Exception ex) { Failed(PatchTable.GetPool, ex); }
        }

        internal static void ClientArrivePrefix(PlayerStore __instance)
        {
            try { BeforeClientArrive?.Invoke(__instance); }
            catch (Exception ex) { Failed(PatchTable.ClientArrive, ex); }
        }

        internal static void SellPrefix(GameItem item)
        {
            try { BeforeSell?.Invoke(item); }
            catch (Exception ex) { Failed(PatchTable.Sell, ex); }
        }

        internal static void SellPostfix()
        {
            try { AfterSell?.Invoke(); }
            catch (Exception ex) { Failed(PatchTable.Sell, ex); }
        }

        internal static void BuyPrefix(GameItem gameItem)
        {
            try { BeforeBuy?.Invoke(gameItem); }
            catch (Exception ex) { Failed(PatchTable.Buy, ex); }
        }

        internal static void BuyPostfix(GameItem gameItem)
        {
            try { AfterBuy?.Invoke(gameItem); }
            catch (Exception ex) { Failed(PatchTable.Buy, ex); }
        }

        internal static void ClientLeavePrefix(PlayerStore __instance)
        {
            try { BeforeClientLeave?.Invoke(__instance); }
            catch (Exception ex) { Failed(PatchTable.ClientLeave, ex); }
        }

        internal static void DialogShownPostfix()
        {
            try { AfterDialogShown?.Invoke(); }
            catch (Exception ex) { Failed(PatchTable.DialogShown, ex); }
        }

        internal static void DialogNormalPostfix()
        {
            try { AfterDialogNormal?.Invoke(); }
            catch (Exception ex) { Failed(PatchTable.DialogNormal, ex); }
        }

        internal static void DialogEndPostfix()
        {
            try { AfterDialogEnd?.Invoke(); }
            catch (Exception ex) { Failed(PatchTable.DialogEnd, ex); }
        }

        internal static void ContextPressPostfix(ItemContextHandler __instance, ISet<KeyCode> keysPressed)
        {
            try { OnContextPress?.Invoke(__instance, keysPressed); }
            catch (Exception ex) { Failed(PatchTable.ContextPress, ex); }
        }

        internal static void ContextReleasePostfix(ItemContextHandler __instance, ISet<KeyCode> keysReleased)
        {
            try { OnContextRelease?.Invoke(__instance, keysReleased); }
            catch (Exception ex) { Failed(PatchTable.ContextRelease, ex); }
        }

        internal static void ContextUpdatePostfix(ItemContextHandler __instance)
        {
            try { OnContextUpdate?.Invoke(__instance); }
            catch (Exception ex) { Failed(PatchTable.ContextUpdate, ex); }
        }

        internal static void ContextResetPostfix()
        {
            try { OnContextReset?.Invoke(); }
            catch (Exception ex) { Failed(PatchTable.ContextReset, ex); }
        }

        internal static void LooksCyclablePostfix(GameItem item, string atlasPath, string[] spriteVariants)
        {
            try { OnLooksCyclable?.Invoke(item, atlasPath, spriteVariants); }
            catch (Exception ex) { Failed(PatchTable.LooksCyclable, ex); }
        }

        internal static void ConfigOpenPostfix(LoadedMod mod, CustomUIWindow __result)
        {
            try { OnConfigOpened?.Invoke(mod, __result); }
            catch (Exception ex) { Failed(PatchTable.ConfigOpen, ex); }
        }
    }
}
