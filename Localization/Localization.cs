// 文本本地化：每个 mod 的语言文本放在它自己文件夹的 content/text/ 下，平铺，不分子文件夹。
//   文件名：<字段>_<语言>.json（tips_en.json、tips_zh.json）；不写字段 = <语言>.json。
//   文件：一个 json 对象。键路径用点连起来：{"feedHint": {"1": "…", "2": "…"}} → feedHint.1、feedHint.2；
//         数组按下标（从 0 起）：{"intro": ["…", "…"]} → intro.0、intro.1。
//         对象和数组都是“组”：取组（Group）得到它下面全部文本，按文件里的顺序。
//   语言：按“语言回退链”逐个找，第一个有这个键的生效（见 BuildChain）。都没有返回键本身，并在日志里提示一次。
// 什么时候读：在注册文件（PEF_package.json，旧名 TextureExtend.json）里用 "text": ["tips", "ui"] 登记了字段的 mod，
//     ready 时把这些字段按当前语言的回退链全部读进内存（ModLocText[modId]）；没登记的，第一次用到时才读。
//     读过就记住（没有这个文件也记住，不重复找）；切换语言时只补读新语言的文件，已经读过的不重读。
//   读文件走游戏的 ModHelper.ReadModFileText（读已知文件名不需要权限）。
//   只在主线程用。
using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json.Linq;

namespace PEFramework
{
    internal static class Localization
    {
        internal const string Root = "content/text/";
        private const string Fallback = "en";

        // 同一种语言的几种写法，按表里的顺序都试一遍（游戏报的是 zh、zh-Hans 这类，作者常写 zh-cn，所以 zh-cn 在前）。
        // 表里没有的语言：先试原样，再试“-”前面的部分（fr-ca → fr），最后英文。要加别名就加一行。
        private static readonly string[][] Aliases =
        {
            new[] { "zh-cn", "zh-hans", "zh", "zh-sg" },
            new[] { "zh-tw", "zh-hant", "zh-hk", "zh-mo" },
            new[] { "pt-br", "ptbr", "pt" },
        };

        // 一个语言文件读进来的样子：叶子（键路径 → 文本）与组（键路径 → 它下面全部文本，按文件顺序）
        private sealed class Table
        {
            internal readonly Dictionary<string, string> leaves = new Dictionary<string, string>();
            internal readonly Dictionary<string, List<string>> groups = new Dictionary<string, List<string>>();
        }

        // ModLocText[modId][文件] → 表（读不到 = 空表）
        private static readonly Dictionary<string, Dictionary<string, Table>> ModLocText = new Dictionary<string, Dictionary<string, Table>>();
        private const string TextField = "text";   // 注册文件里登记文本字段的那一项
        private static readonly Dictionary<Assembly, string> owners = new Dictionary<Assembly, string>();                                       // 程序集 → mod ID
        private static readonly HashSet<string> warned = new HashSet<string>();
        private static readonly Table none = new Table();
        private static readonly IReadOnlyList<string> noGroup = new string[0];
        private static string[] chain = { Fallback };
        private static string locale = "";

        /// <summary>语言换了（回退链已更新）。界面据此重画文字。</summary>
        internal static event Action Changed;

        /// <summary>现在的语言回退链（小写），例如 zh → [zh-cn, zh-hans, zh, zh-sg, en]。</summary>
        internal static IList<string> Chain => chain;

        // ── 生命周期（由入口调） ──

        /// <summary>ready：定下当前语言，把各 mod 登记过的文本读进内存。要在 Host.LocaleReady 设为 true 之后调。</summary>
        internal static void Ready()
        {
            Rebuild();
            PreloadAll();
        }

        /// <summary>玩家换了游戏语言（订阅由 Patches 做，转到这里）。</summary>
        internal static void LocaleChanged() { Rebuild(); }

        /// <summary>某个 mod 的资源重载了（作者调试时）：丢掉它的文本与注册文件，按登记重读。</summary>
        internal static void ModLoaded(LoadedMod mod)
        {
            if (mod?.Manifest == null) return;

            ModLocText.Remove(mod.Manifest.ID);
            PackageFiles.Forget(mod.Manifest.ID);

            Preload(mod.Manifest.ID);
        }

        internal static void Shutdown()
        {
            ModLocText.Clear(); owners.Clear(); warned.Clear(); Changed = null;
            chain = new[] { Fallback }; locale = "";
        }

        /// <summary>清掉读过的全部文本（调试面板“重读文本”）。</summary>
        internal static void Reload() { ModLocText.Clear(); warned.Clear(); PreloadAll(); }

        // 按登记全读——启用中的 mod 里在注册文件登记了文本字段的，按当前回退链全部读进 ModLocText
        private static void PreloadAll()
        {
            try { 
                foreach (LoadedMod m in ModLoader.Mods) if (m?.Manifest != null && m.IsEnabled) Preload(m.Manifest.ID);
            }
            catch (Exception ex) { Log.Error("text preload", ex); }
        }

        private static void Preload(string modId)
        {
            foreach (string field in PackageFiles.List(modId, TextField))
            {
                if (!SafeField(field)) { Log.Error("text preload", $"{modId}: bad field name '{field}'"); continue; }
                foreach (string lang in chain) Load(modId, Root + FileName(field, lang));
            }
        }

        // ── 取文本 ──
        internal static string Get(string modId, string field, string keyPath, object[] args)
        {
            if (string.IsNullOrEmpty(keyPath)) return "";

            string text = null;
            foreach (Table t in Tables(modId, field)) if (t.leaves.TryGetValue(keyPath, out text)) break;

            if (text == null)
            {
                Missing(modId, field, keyPath);
                return keyPath;
            }

            if (args == null || args.Length == 0) return text;
            try { return string.Format(text, args); }
            catch (FormatException ex) { 
                Log.Error("text format", $"{modId} · ${keyPath}: ${ex.Message}"); 
                return text; 
            }
        }

        /// <summary>一个组下面的全部文本（按文件顺序）。键路径指向的是单条文本时，返回只有它一条的组；找不到返回空组。</summary>
        internal static IReadOnlyList<string> Group(string modId, string field, string keyPath)
        {
            string path = keyPath ?? "";
            foreach (Table t in Tables(modId, field))
            {
                if (t.groups.TryGetValue(path, out List<string> g)) return g;
                if (t.leaves.TryGetValue(path, out string one)) return new[] { one };
            }
            Missing(modId, field, path);
            return noGroup;
        }

        internal static bool Has(string modId, string field, string keyPath)
        {
            string path = keyPath ?? "";
            foreach (Table t in Tables(modId, field)) if (t.leaves.ContainsKey(path) || t.groups.ContainsKey(path)) return true;
            return false;
        }

        private static void Missing(string modId, string field, string keyPath)
        {
            if (warned.Add($"{modId}|{field}|{keyPath}")) Log.Warn("text missing: " + (modId ?? "(unknown mod)") + $" · {Root}" + FileName(field, "<lang>") + " · " + keyPath);
        }

        // 按语言回退链排好的各个文件（读不到的是空表）
        private static IEnumerable<Table> Tables(string modId, string field)
        {
            if (string.IsNullOrEmpty(modId) || !SafeField(field)) yield break;
            foreach (string lang in chain) yield return Load(modId, Root + FileName(field, lang));
        }

        /// <summary>这个程序集属于哪个 mod（LocKey 按调用方认 mod 用）。认不出返回 null。</summary>
        internal static string ModOf(Assembly assembly)
        {
            if (assembly == null) return null;
            if (owners.TryGetValue(assembly, out string id)) return id;
            id = null;
            try
            {
                string location = assembly.IsDynamic ? "" : assembly.Location ?? "";
                foreach (LoadedMod m in ModLoader.Mods)
                {
                    if (m?.Manifest == null) continue;
                    if (m.Assembly == assembly) { id = m.Manifest.ID; break; }

                    // 一个 mod 带好几个 DLL：主程序集以外的按“DLL 在不在这个 mod 的文件夹里”认
                    if (id == null && location.Length > 0 && !string.IsNullOrEmpty(m.FolderPath)
                        && location.StartsWith(System.IO.Path.GetFullPath(m.FolderPath), StringComparison.OrdinalIgnoreCase)) id = m.Manifest.ID;
                }
            }
            catch (Exception ex) { Log.Error("text owner", ex); }
            if (id == null && assembly == typeof(Localization).Assembly) id = Host.ModId;
            owners[assembly] = id;
            return id;
        }

        private static string FileName(string field, string lang)
        {
            string f = (field ?? "").Trim();
            return (f.Length == 0 ? "" : f + "_") + lang + ".json";
        }

        // 字段只是文件名的前半段：不许带路径分隔符，也不许往上跳出 content/text/
        private static bool SafeField(string field)
        {
            if (string.IsNullOrEmpty(field)) return true;
            return field.IndexOfAny(new[] { '/', '\\', ':' }) < 0 && field.IndexOf("..", StringComparison.Ordinal) < 0;
        }

        private static Table Load(string modId, string path)
        {
            // 按 mod 分开存（ModLocText[modId][文件]）
            if (!ModLocText.TryGetValue(modId, out Dictionary<string, Table> mine))
            {
                ModLocText[modId] = mine = new Dictionary<string, Table>();
            }

            if (mine.TryGetValue(path, out Table t)) return t;
            t = none;

            try
            {
                string json = ModHelper.ReadModFileText(modId, path);
                if (!string.IsNullOrEmpty(json))
                {
                    t = new Table();
                    Collect(JObject.Parse(json), "", t);
                }
            }
            catch (Exception ex) { Log.Error("text file", modId + " · " + path + ": " + ex.GetType().Name + ": " + ex.Message); t = none; }
            mine[path] = t;
            return t;
        }

        // 把一个组（对象或数组）摊平：叶子记进 leaves，每一层组都记下它下面的全部文本。返回这一组的文本（给上一层组用）。
        private static List<string> Collect(JToken node, string path, Table into)
        {
            var mine = new List<string>();
            IEnumerable<KeyValuePair<string, JToken>> children = node is JObject obj ? Children(obj) : Children((JArray)node);

            foreach (KeyValuePair<string, JToken> c in children)
            {
                string key = path.Length == 0 ? c.Key : path + "." + c.Key;
                if (c.Value is JObject || c.Value is JArray) mine.AddRange(Collect(c.Value, key, into));
                else
                {
                    string text = c.Value.Type == JTokenType.String ? (string)c.Value : c.Value.ToString();
                    into.leaves[key] = text;
                    mine.Add(text);
                }
            }
            into.groups[path] = mine;
            return mine;
        }

        private static IEnumerable<KeyValuePair<string, JToken>> Children(JObject obj)
        {
            foreach (JProperty p in obj.Properties()) yield return new KeyValuePair<string, JToken>(p.Name, p.Value);
        }

        private static IEnumerable<KeyValuePair<string, JToken>> Children(JArray arr)
        {
            for (int i = 0; i < arr.Count; i++) yield return new KeyValuePair<string, JToken>(i.ToString(), arr[i]);
        }

        // ── 语言 ──
        private static void Rebuild()
        {
            string code = "";
            if (Host.LocaleReady)
            {
                try { code = ModHelper.GetCurrentLocale()?.Identifier.Code ?? ""; }
                catch (Exception) { code = ""; }
            }
            code = code.Trim().ToLowerInvariant().Replace('_', '-');
            if (code == locale && locale.Length > 0) return;
            locale = code;
            chain = BuildChain(code);
            Log.Info("text language: " + (code.Length == 0 ? "(none)" : code) + " → " + string.Join(", ", chain));

            // 换语言后补读
            if (ModLocText.Count > 0) PreloadAll();   // 换了语言：登记过的字段补读新语言的文件（ready 之前还没读过，不在这里读）
            Action changed = Changed;
            if (changed == null) return;
            foreach (Delegate d in changed.GetInvocationList())
            {
                try { ((Action)d)(); }
                catch (Exception ex) { Log.Error("text language listener", ex); }
            }
        }

        private static string[] BuildChain(string code)
        {
            var list = new List<string>();
            void Add(string c) { if (!string.IsNullOrEmpty(c) && !list.Contains(c)) list.Add(c); }

            if (code.Length > 0)
            {
                string[] group = Array.Find(Aliases, g => Array.IndexOf(g, code) >= 0);
                if (group != null) foreach (string c in group) Add(c);   // 同一种语言按表里的顺序（作者最常写的在前）
                else Add(code);
                int dash = code.IndexOf('-');
                if (dash > 0) Add(code.Substring(0, dash));
            }
            Add(Fallback);
            return list.ToArray();
        }

        // ── 调试 ──
        internal static string Report()
        {
            int loaded = 0, keys = 0;
            foreach (Dictionary<string, Table> mine in ModLocText.Values)
                foreach (Table t in mine.Values) if (t != none) { loaded++; keys += t.leaves.Count; }

            return "texts: language " 
            + (locale.Length == 0 ? "(none)" : locale) 
            + $" → {string.Join(",", chain)} · ${ModLocText.Count} mods(s), {loaded} file(s) read, ${keys}key(s) · ${warned.Count} missing";
        }
    }
}
