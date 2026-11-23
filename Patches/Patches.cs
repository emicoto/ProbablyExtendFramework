// Patches › Patches —— 接触面的安装器。按 PatchTable 的两张表干活：
//   接口表（补丁 / 事件 / 读数）逐行安装——哪一行装不上只影响它自己，其余照常，记一条日志；
//   功能表在 ready 前结算一次——一个功能开着 = 它要的接口全装上了 + 它依赖的功能都开着。
//   上层只问 Patches.On(Feature.X)：开着才往插槽里填处理函数。插槽空着，补丁体直接放行原版。
//   不用 [HarmonyPatch] / PatchAll：那是整批安装，一个目标失效会连累全部。
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;

namespace PEFramework
{
    /// <summary>接口表的一行。只由 PatchTable 用 Patch / Event / Read 三个方法造。</summary>
    internal sealed class PortRow
    {
        internal enum Kinds { Patch, Event, Read }

        internal string name;
        internal Kinds kind;
        internal bool late;                        // ready 时才装（例如本地化事件：enable 时碰它会弄坏游戏的本地化表）
        internal Func<MethodBase> target;          // patch：目标方法
        internal HarmonyMethod prefix, postfix;    // patch：补丁体
        internal Action subscribe, unsubscribe;    // event
        internal Func<string> probe;               // read：返回 null = 正常，否则是问题说明
        internal string feature;                   // read：属于哪个功能（只用于报告）

        internal bool ok;
        internal string status = "not installed";

        /// <summary>一个 Harmony 补丁。target 写成 lambda：目标在新版游戏里没了，只有这一行在安装时失败。</summary>
        internal static PortRow Patch(string name, Func<MethodBase> target, HarmonyMethod prefix = null, HarmonyMethod postfix = null)
        {
            return new PortRow { name = name, kind = Kinds.Patch, target = target, prefix = prefix, postfix = postfix };
        }

        /// <summary>一个游戏事件的订阅。订阅 / 退订各写成一个 lambda，理由同上。</summary>
        internal static PortRow Event(string name, Action subscribe, Action unsubscribe, bool late = false)
        {
            return new PortRow { name = name, kind = Kinds.Event, subscribe = subscribe, unsubscribe = unsubscribe, late = late };
        }

        /// <summary>一处直接读的游戏内部。不改变行为，只在自检时探一下（进店面之前多半读不到，返回 null 当正常）。</summary>
        internal static PortRow Read(string name, string feature, Func<string> probe)
        {
            return new PortRow { name = name, kind = Kinds.Read, probe = probe, feature = feature, status = "" };
        }
    }

    /// <summary>功能表的一行：一个功能要哪几个接口、依赖哪几个功能（依赖只能写表里排在它前面的）。</summary>
    internal sealed class FeatureRow
    {
        internal string id;
        internal string[] ports, requires;

        internal bool on;
        internal string why = "not resolved";      // 关着的原因（报告用）

        internal static FeatureRow Of(string id, string[] ports, params string[] requires)
        {
            return new FeatureRow { id = id, ports = ports ?? new string[0], requires = requires ?? new string[0] };
        }
    }

    internal static class Patches
    {
        private static Harmony harmony;
        private static bool resolved;
        private static readonly Dictionary<string, PortRow> portsByName = new Dictionary<string, PortRow>();
        private static readonly Dictionary<string, FeatureRow> featuresById = new Dictionary<string, FeatureRow>();
        private static readonly HashSet<string> switchedOff = new HashSet<string>();

        // ── 生命周期（由入口调） ──

        /// <summary>enable：装接口表里不带 late 的全部行（补丁、游戏事件）。</summary>
        internal static void Install() { Index(); InstallRows(false); }

        /// <summary>ready：装带 late 的行。</summary>
        internal static void InstallLate() { Index(); InstallRows(true); }

        /// <summary>ready 前：结算功能表。之后 On() 才有答案；再调一次会按现在的接口状态重算。</summary>
        internal static void Resolve()
        {
            Index();
            var seen = new HashSet<string>();

            foreach (FeatureRow f in PatchTable.FeatureRows)
            {
                f.on = true; f.why = "";
                if (switchedOff.Contains(f.id)) { f.on = false; f.why = "switched off"; }

                foreach (string p in f.ports)
                {
                    if (!f.on) break;
                    if (!portsByName.TryGetValue(p, out PortRow row)) { f.on = false; f.why = "table error: no port " + p; }
                    else if (!row.ok) { f.on = false; f.why = "port failed: " + p; }
                }

                foreach (string r in f.requires)
                {
                    if (!f.on) break;
                    if (!seen.Contains(r)) { f.on = false; f.why = "table error: " + r + " must be listed before " + f.id; }
                    else if (!featuresById[r].on) { f.on = false; f.why = "needs " + r; }
                }

                seen.Add(f.id);
                if (f.why.StartsWith("table error")) Log.Error("feature table", f.id + ": " + f.why);
            }
            resolved = true;
        }

        /// <summary>disable：退全部事件、撤全部补丁、清空插槽，功能全部算关。</summary>
        internal static void Uninstall()
        {
            foreach (PortRow p in PatchTable.PortRows)
            {
                if (p.kind != PortRow.Kinds.Event || !p.ok) continue;
                try { 
                    p.unsubscribe(); 
                }
                catch (Exception ex) { 
                    Log.Warn("event " + p.name + " not removed: " + ex.Message); 
                }
            }
            try { 
                harmony?.UnpatchAll(Host.HarmonyId); 
            }
            catch (Exception ex) { 
                Log.Warn("unpatch failed: " + ex.Message); 
            }

            foreach (PortRow p in PatchTable.PortRows) if (p.kind != PortRow.Kinds.Read) { p.ok = false; p.status = "not installed"; }

            foreach (FeatureRow f in PatchTable.FeatureRows) { f.on = false; f.why = "not resolved"; }

            Hooks.Clear();
            Events.Clear();
            resolved = false;
        }

        // ── 上层问的 ──

        /// <summary>这个功能开着没有（ready 之前一律 false）。上层据此决定填不填插槽。</summary>
        internal static bool On(string feature)
        {
            return resolved && featuresById.TryGetValue(feature, out FeatureRow f) && f.on;
        }

        /// <summary>这个接口装上了没有（一般问 On 就够了；这个给调试面板用）。</summary>
        internal static bool Ok(string port) { return portsByName.TryGetValue(port, out PortRow p) && p.ok; }

        /// <summary>在 Resolve 之前关掉一个功能（以后给设置项 / 兼容判断用）。关掉的功能，依赖它的也跟着关。</summary>
        internal static void SwitchOff(string feature) { if (feature != null) switchedOff.Add(feature); }

        /// <summary>关着的功能（不含被手动关掉的）。全开返回空表。</summary>
        internal static List<string> FeaturesOff()
        {
            var off = new List<string>();
            foreach (FeatureRow f in PatchTable.FeatureRows) if (!f.on && !switchedOff.Contains(f.id)) off.Add(f.id);
            return off;
        }

        /// <summary>一行摘要：装上的接口数 / 总数，开着的功能数 / 总数（读数探针不算）。</summary>
        internal static string Brief()
        {
            int ports = 0, portsOk = 0, features = 0, featuresOn = 0;

            foreach (PortRow p in PatchTable.PortRows) { 

                if (p.kind == PortRow.Kinds.Read) continue; 
                ports++;
                if (p.ok) portsOk++;
            }
            foreach (FeatureRow f in PatchTable.FeatureRows) { 
                features++; 
                if (f.on) featuresOn++; 
            }

            return $"{portsOk}/{ports} hooks, {featuresOn}/{features} features";
        }

        /// <summary>接触面自检：每个功能一行（关着的附原因），每个接口一行。出错与耗时的记录由 Dev/Helper.Summary 接在后面。</summary>
        internal static string Report()
        {
            var b = new StringBuilder("features:");

            foreach (FeatureRow f in PatchTable.FeatureRows)
                b.Append("\n  ").Append(f.on ? "√ " : "× ").Append(f.id).Append(f.on ? "" : "  → " + f.why);

            b.Append("\ngame surface:");
            int bad = 0;
            foreach (PortRow p in PatchTable.PortRows)
            {
                string state;
                if (p.kind != PortRow.Kinds.Read) state = p.ok ? "ok" : p.status;
                else
                {
                    try { state = p.probe() ?? "ok"; }
                    catch (Exception ex) { state = ex.GetType().Name + ": " + ex.Message; }
                }
                if (state != "ok") bad++;
                b.Append("\n  ").Append(state == "ok" ? "√ " : "× ")
                 .Append(p.kind == PortRow.Kinds.Patch ? "patch " : p.kind == PortRow.Kinds.Event ? "event " : "read  ").Append(p.name)
                 .Append(p.kind == PortRow.Kinds.Read ? "  [" + p.feature + "]" : "")
                 .Append(state == "ok" ? "" : "  → " + state);
            }
            b.Append("\n  ").Append(bad == 0 ? "all " + PatchTable.PortRows.Length + " ok" : bad + " of " + PatchTable.PortRows.Length + " need attention");
            return b.ToString();
        }

        // ── 内部 ──

        private static void Index()
        {
            if (portsByName.Count > 0) return;

            foreach (PortRow p in PatchTable.PortRows)
                if (!portsByName.ContainsKey(p.name)) portsByName.Add(p.name, p);
                else Log.Error("port table", "duplicate port " + p.name);

            foreach (FeatureRow f in PatchTable.FeatureRows)
                if (!featuresById.ContainsKey(f.id)) featuresById.Add(f.id, f);
                else Log.Error("feature table", "duplicate feature " + f.id);
        }

        private static void InstallRows(bool late)
        {
            if (harmony == null) harmony = new Harmony(Host.HarmonyId);
            
            foreach (PortRow p in PatchTable.PortRows)
            {
                if (p.kind == PortRow.Kinds.Read || p.late != late || p.ok) continue;
                try
                {
                    if (p.kind == PortRow.Kinds.Patch)
                    {
                        MethodBase m = p.target();
                        if (m == null) throw new MissingMethodException("target not found");
                        harmony.Patch(m, p.prefix, p.postfix);
                    }
                    else p.subscribe();
                    p.ok = true;
                    p.status = "ok";
                }
                catch (Exception ex)
                {
                    p.ok = false;
                    p.status = ex.GetType().Name + ": " + ex.Message;
                    Log.Warn((p.kind == PortRow.Kinds.Patch ? "patch " : "event ") + p.name + " not installed (" + p.status + ")");
                }
            }
        }
    }
}
