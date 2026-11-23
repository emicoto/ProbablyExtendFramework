// Patches › PatchTable —— 框架对游戏的全部接触，集中在这一个文件的两张表里。游戏更新后对这一处就够了。
//   接口表 PortRows：每行一个补丁 / 事件 / 读数。补丁体在 Hooks.cs，事件转发在 Events.cs，它们只把调用转给插槽。
//   功能表 FeatureRows：每行一个功能——要哪几个接口、依赖哪几个功能。ready 前由 Patches.Resolve 结算。
//   加一个接触点 = 接口表加一行 + 补丁体 / 转发加一个方法 + 把它写进用到它的功能那一行。
//   写法规矩：
// Claude's Note: 写法规矩按 ModScanner 源码（1.0.0.14/15）重新核对过，改成实际的判定口径。
//     · 目标写成 () => AccessTools.Method(typeof(游戏类), ...)，typeof 必须写在这一行里：
//       扫描器追的是"类型从哪来"——写死的游戏类 / 本 mod 类随便查；类型要是从参数、字段、泛型传进来，
//       会被判成 reflection-external（要权限，且游戏已标为即将淘汰，以后可能直接拒载）。方法名算出来的倒不管。
//       所以别把 AccessTools.Method 包进辅助方法里，也别做表驱动循环。
//     · 补丁体用 Hook(nameof(Hooks.方法)) 造——它只是 new HarmonyMethod(typeof(Hooks), 名字) 的简写，Hooks 是本 mod 的类，扫描不管。
//     · 目标与订阅都写成 lambda：游戏删了 / 改名了某个目标，只有那一行装不上。
//     · 功能的依赖只能写排在它前面的功能（结算按表的顺序一遍走完）。
using System;
using HarmonyLib;

namespace PEFramework
{
    /// <summary>功能 ID。上层问 Patches.On(Feature.X)。</summary>
    internal static class Feature
    {
        internal const string
            Boot = "boot",                          // 框架启动确认（本 mod 资源载入完 = ready）
            Checkpoint = "checkpoint",              // 读档 / 开关店 / 入睡 / 起床 / 过夜 这些时间点
            VisitorList = "visitorList",            // 当日来客名单：开店时取游戏排好的名单，各 mod 加人后刷新
            PortraitSource = "portraitSource",      // 取立绘时按选中的来源给图
            PortraitPool = "portraitPool",          // 新立绘加入来客立绘池
            CounterVisit = "counterVisit",          // 来客登场时按 visit 标签定图
            CounterReact = "counterReact",          // 成交 / 离开时按 sold、bought、leave 标签换差分
            DialogPosition = "dialogPosition",      // 来客对话框跟着立绘位置走
            ItemTextures = "itemTextures",          // 道具贴图（按检测点更新受管清单）
            ItemPicker = "itemPicker",              // 右键菜单的“选图”按钮
            ItemCycleLooks = "itemCycleLooks",      // 原版外观循环道具也能手动选图
            ConfigNumbers = "configNumbers",        // 设置窗口的滑杆旁显示数字
            LocaleFollow = "localeFollow";          // 玩家换语言后文本跟着换
    }

    internal static class PatchTable
    {
        // ── 接口名（报告与功能表里用；Hooks / Events 报错时也用这些名字） ──
        internal const string
            // 游戏官方事件
            AssetsLoaded       = "ModHook.OnModAssetsLoaded",
            GameLoadedInit     = "ModHook.OnGameLoadedInit",
            GameLoadedNormal   = "ModHook.OnGameLoadedNormal",
            GameLoadedLate     = "ModHook.OnGameLoadedLate",
            ShutterOpened      = "ModHook.OnShutterOpenedLate",
            ShutterClosed      = "ModHook.OnShutterClosedLate",
            GoingSleepEarly    = "ModHook.OnGoingSleepEarly",
            GoingSleepLate     = "ModHook.OnGoingSleepLate",
            WakingUp           = "ModHook.OnWakingUpLate",
            NightlyServices    = "ModHook.OnHandlingNightlyServicesLate",
            CustomersGenerated = "ModHook.OnGenerateCustomerVeryLate",
            LocaleChanged      = "LocalizationSettings.SelectedLocaleChanged",
            // 立绘
            GetSprite          = "SpriteDict.GetSprite",
            GetPool            = "SpriteDict.GetPool",
            // 柜台
            ClientArrive       = "PlayerStore.GetNextClient",
            Sell               = "PlayerStore.SellItem",
            Buy                = "PlayerStore.OnItemBought",
            ClientLeave        = "PlayerStore.DismissCurrentClient",
            // 对话框
            DialogShown        = "DialogUIManager.DisplayClientText",
            DialogNormal       = "DialogUIManager.SetNormalMode",
            DialogEnd          = "DialogUIManager.EndConversation",
            // 右键菜单
            ContextPress       = "ItemContextHandler.OnEventPress",
            ContextRelease     = "ItemContextHandler.OnEventRelease",
            ContextUpdate      = "ItemContextHandler.OnEventUpdate",
            ContextReset       = "ItemContextHandler.OnEventReset",
            // 外观循环、设置窗口
            LooksCyclable      = "ToggleAppearanceHelper.MakeSpriteCyclable",
            ConfigOpen         = "ModConfigWindow.Open";

        // Claude's Note: 补丁体简写（原来这里是一个没被用到的 HookEvent 反射辅助，已换掉）。priority 不填 = Harmony 默认。
        private static HarmonyMethod Hook(string hooksMethod, int priority = -1)
        {
            return new HarmonyMethod(typeof(Hooks), hooksMethod) { priority = priority };
        }

        // ════════════════════ 接口表 ════════════════════
        internal static readonly PortRow[] PortRows =
        {
            // ── 游戏官方事件（每个只订阅一次，转给 Events 的插槽） ──
            PortRow.Event(AssetsLoaded,
                    () => ModHook.OnModAssetsLoaded += Events.OnModAssetsLoaded,
                    () => ModHook.OnModAssetsLoaded -= Events.OnModAssetsLoaded
            ),


            PortRow.Event(GameLoadedInit,
                    () => ModHook.OnGameLoadedInit += Events.OnGameLoadedInit,
                    () => ModHook.OnGameLoadedInit -= Events.OnGameLoadedInit
            ),

            PortRow.Event(GameLoadedNormal,
                    () => ModHook.OnGameLoadedNormal += Events.OnGameLoadedNormal,
                    () => ModHook.OnGameLoadedNormal -= Events.OnGameLoadedNormal
            ),

            PortRow.Event(GameLoadedLate,
                    () => ModHook.OnGameLoadedLate += Events.OnGameLoadedLate,
                    () => ModHook.OnGameLoadedLate -= Events.OnGameLoadedLate
            ),

            PortRow.Event(ShutterOpened,
                    () => ModHook.OnShutterOpenedLate += Events.OnShutterOpened,
                    () => ModHook.OnShutterOpenedLate -= Events.OnShutterOpened
            ),

            PortRow.Event(ShutterClosed,
                    () => ModHook.OnShutterClosedLate += Events.OnShutterClosed,
                    () => ModHook.OnShutterClosedLate -= Events.OnShutterClosed
            ),

            PortRow.Event(GoingSleepEarly,
                    () => ModHook.OnGoingSleepEarly += Events.OnGoingSleepEarly,
                    () => ModHook.OnGoingSleepEarly -= Events.OnGoingSleepEarly
            ),

            PortRow.Event(GoingSleepLate,
                    () => ModHook.OnGoingSleepLate += Events.OnGoingSleepLate,
                    () => ModHook.OnGoingSleepLate -= Events.OnGoingSleepLate
            ),

            PortRow.Event(WakingUp,
                    () => ModHook.OnWakingUpLate += Events.OnWakingUp,
                    () => ModHook.OnWakingUpLate -= Events.OnWakingUp
            ),

            PortRow.Event(NightlyServices,
                    () => ModHook.OnHandlingNightlyServicesLate += Events.OnNightlyServices,
                    () => ModHook.OnHandlingNightlyServicesLate -= Events.OnNightlyServices
            ),

            PortRow.Event(CustomersGenerated,
                    () => ModHook.OnGenerateCustomerVeryLate += Events.OnCustomersGenerated,
                    () => ModHook.OnGenerateCustomerVeryLate -= Events.OnCustomersGenerated
            ),
            
            // ready 时才订阅：enable 时加载器还在 Awake，提前碰 LocalizationSettings 会弄坏游戏的本地化表
            PortRow.Event(LocaleChanged,
                () => UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocaleChanged += Events.OnLocaleChanged,
                () => UnityEngine.Localization.Settings.LocalizationSettings.SelectedLocaleChanged -= Events.OnLocaleChanged, 
                late: true),

            // Claude's Note: 补丁行压成"名字 | 目标 | 补丁体"三段，一个补丁一到两行。
            // ── 立绘：取图入口、来客立绘池（postfix 排在所有 mod 之后：原版和别的 mod 先走完，框架最后裁决） ──
            PortRow.Patch(GetSprite,
                () => AccessTools.Method(typeof(SpriteDict),
                nameof(SpriteDict.GetSprite)),
                prefix: Hook(nameof(Hooks.GetSpritePrefix)), 
                postfix: Hook(nameof(Hooks.GetSpritePostfix), 
                Priority.Last)),

            PortRow.Patch(GetPool,
                () => AccessTools.Method(typeof(SpriteDict),
                nameof(SpriteDict.GetPool)),
                postfix: Hook(nameof(Hooks.GetPoolPostfix),
                Priority.Last)),

            // ── 柜台：登场、成交、离开 ──
            PortRow.Patch(ClientArrive,
                () => AccessTools.Method(typeof(PlayerStore),
                nameof(PlayerStore.GetNextClient)),
                prefix: Hook(nameof(Hooks.ClientArrivePrefix))),

            PortRow.Patch(Sell,
                () => AccessTools.Method(typeof(PlayerStore),
                nameof(PlayerStore.SellItem), new[] { typeof(GameItem) }),
                prefix: Hook(nameof(Hooks.SellPrefix)),
                postfix: Hook(nameof(Hooks.SellPostfix))
                ),

            PortRow.Patch(Buy,
                () => AccessTools.Method(typeof(PlayerStore), 
                nameof(PlayerStore.OnItemBought), new[] { typeof(GameItem), typeof(int) }),
                prefix: Hook(nameof(Hooks.BuyPrefix)), postfix: Hook(nameof(Hooks.BuyPostfix))
            ),

            PortRow.Patch(ClientLeave,
                () => AccessTools.Method(typeof(PlayerStore),
                nameof(PlayerStore.DismissCurrentClient), new[] { typeof(bool), typeof(bool), typeof(bool) }),
                prefix: Hook(nameof(Hooks.ClientLeavePrefix))
            ),

            // ── 对话框位置 ──
            PortRow.Patch(DialogShown,
                () => AccessTools.Method(typeof(DialogUIManager), 
                nameof(DialogUIManager.DisplayClientText)), 
                postfix: Hook(nameof(Hooks.DialogShownPostfix))
            ),

            PortRow.Patch(DialogNormal,
                () => AccessTools.Method(typeof(DialogUIManager), 
                nameof(DialogUIManager.SetNormalMode)),     
                postfix: Hook(nameof(Hooks.DialogNormalPostfix))
            ),

            PortRow.Patch(DialogEnd,
                () => AccessTools.Method(typeof(DialogUIManager), 
                nameof(DialogUIManager.EndConversation)),   
                postfix: Hook(nameof(Hooks.DialogEndPostfix))
            ),

            // ── 右键菜单（这几个原方法是 protected，只能写名字字符串） ──
            PortRow.Patch(ContextPress,
                () => AccessTools.Method(typeof(ItemContextHandler), "OnEventPress"),
                postfix: Hook(nameof(Hooks.ContextPressPostfix))
            ),

            PortRow.Patch(ContextRelease,
                () => AccessTools.Method(typeof(ItemContextHandler), "OnEventRelease"),
                postfix: Hook(nameof(Hooks.ContextReleasePostfix))
            ),

            PortRow.Patch(ContextUpdate,
                () => AccessTools.Method(typeof(ItemContextHandler), "OnEventUpdate"),
                postfix: Hook(nameof(Hooks.ContextUpdatePostfix))
            ),

            PortRow.Patch(ContextReset,
                () => AccessTools.Method(typeof(ItemContextHandler), "OnEventReset"),
                postfix: Hook(nameof(Hooks.ContextResetPostfix))
            ),

            // ── 原版外观循环（物品每次生成都会调一次）、设置窗口 ──
            PortRow.Patch(LooksCyclable,
                () => AccessTools.Method(typeof(ToggleAppearanceHelper),
                nameof(ToggleAppearanceHelper.MakeSpriteCyclable)),
                postfix: Hook(nameof(Hooks.LooksCyclablePostfix))
            ),

            PortRow.Patch(ConfigOpen,
                () => AccessTools.Method(typeof(ModConfigWindow),
                nameof(ModConfigWindow.Open), new[] { typeof(LoadedMod) }),
                postfix: Hook(nameof(Hooks.ConfigOpenPostfix))
            ),

            // ── 读数：不打补丁、直接读的游戏内部（只在自检时探；没进店面时对象不在，算正常） ──
            PortRow.Read("EmporiumEntry.pixelPerfectCamera", Feature.CounterVisit,
                () => EmporiumEntry.Instance == null ? null 
                : EmporiumEntry.Instance.pixelPerfectCamera == null ? "camera not found" 
                : null),

            PortRow.Read("StoreClientMono.image", Feature.CounterVisit,
                () => StoreClientMono.Instance == null ? null 
                : StoreClientMono.Instance.image == null ? "renderer not found" 
                : null),

            PortRow.Read("DialogUIManager.clientBubble", Feature.DialogPosition,
                () => DialogUIManager.Instance == null ? null 
                : DialogUIManager.Instance.clientBubble == null 
                || DialogUIManager.Instance.clientNameBubble == null ? "bubble objects missing" 
                : null),
        };

        // ════════════════════ 功能表 ════════════════════
        //   功能 ID                         要的接口                                               依赖的功能（只能写排在前面的）
        internal static readonly FeatureRow[] FeatureRows =
        {
            FeatureRow.Of(Feature.Boot,           new[] { AssetsLoaded }),

            FeatureRow.Of(Feature.LocaleFollow,   new[] { LocaleChanged },              Feature.Boot),

            FeatureRow.Of(Feature.Checkpoint,
                    new[] { GameLoadedInit, GameLoadedNormal, GameLoadedLate, ShutterOpened, ShutterClosed,
                    GoingSleepEarly, GoingSleepLate, WakingUp, NightlyServices }, 
                    Feature.Boot
            ),

            FeatureRow.Of(Feature.VisitorList,    new[] { CustomersGenerated },         Feature.Checkpoint),
            FeatureRow.Of(Feature.PortraitSource, new[] { GetSprite },                  Feature.Boot),
            FeatureRow.Of(Feature.PortraitPool,   new[] { GetPool },                    Feature.PortraitSource),
            FeatureRow.Of(Feature.CounterVisit,   new[] { ClientArrive },               Feature.PortraitSource),   // 不依赖名单：名单里没有的客人，登场时当场备图
            FeatureRow.Of(Feature.CounterReact,   new[] { Sell, Buy, ClientLeave },     Feature.CounterVisit),

            FeatureRow.Of(Feature.DialogPosition, 
                    new[] { DialogShown, DialogNormal, DialogEnd },
                    Feature.CounterVisit
            ),

            FeatureRow.Of(Feature.ItemTextures,   new string[0],                        Feature.Checkpoint),
            FeatureRow.Of(Feature.ItemPicker,
                    new[] { ContextPress, ContextRelease, ContextUpdate, ContextReset },
                    Feature.ItemTextures
            ),
            
            FeatureRow.Of(Feature.ItemCycleLooks, new[] { LooksCyclable },              Feature.ItemPicker),
            FeatureRow.Of(Feature.ConfigNumbers,  new[] { ConfigOpen },                 Feature.Boot),
        };
    }
}
