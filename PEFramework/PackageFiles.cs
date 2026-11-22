//   各 mod 根目录的框架注册文件。优先读 PEF_package.json，没有再读旧名 TextureExtend.json（旧名只作候选，不再写进文档）。
//   读文件走 ModHelper.ReadModFileText（读已知文件名不需要权限；“列出根目录所有 json”要 files 权限，所以只认固定的文件名）。
//   每个 mod 读一次就记住（没有注册文件也记住）；mod 资源重载时 Forget。文本、图包登记等各节点都从这里拿，不各读各的。
using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace ProbablyExtendFramework
{
    internal static class PackageFiles
    {
        /// <summary>注册文件名，按顺序找，第一个存在的生效。</summary>
        internal static readonly string[] Names = { "PEF_package.json", "TextureExtend.json" };

        private sealed class Entry { internal string name; internal JObject json; }
        private static readonly Dictionary<string, Entry> read = new Dictionary<string, Entry>();

        /// <summary>这个 mod 的注册文件内容；没有、或读不了返回 null。</summary>
        internal static JObject JGet(string modId) { return Get(modId)?.json; }

        /// <summary>这个 mod 用的是哪个注册文件名；没有返回 null。</summary>
        internal static string NameOf(string modId) { return Get(modId)?.name; }

        /// <summary>注册文件里的一个字符串列表：既认数组 ["a","b"]，也认逗号分隔的 "a, b"。没有这一项返回空表。</summary>
        internal static List<string> List(string modId, string field)
        {
            var list = new List<string>();
            JToken t = JGet(modId)?[field];
            if (t is JArray arr)
            { 
                foreach (JToken x in arr) Add(list, x.Type == JTokenType.String ? (string)x : x.ToString()); 
            }
            else if (t != null && t.Type == JTokenType.String){
                foreach (string x in ((string)t).Split(',')) Add(list, x);
            }
            return list;
        }

        private static void Add(List<string> list, string item)
        {
            string s = (item ?? "").Trim();
            if (!list.Contains(s)) list.Add(s);   // 空字符串也收：代表“不分字段”的那个文件
        }

        internal static void Forget(string modId) { if (modId != null) read.Remove(modId); }
        internal static void Clear() { read.Clear(); }

        private static Entry Get(string modId)
        {
            if (string.IsNullOrEmpty(modId)) return null;

            if (read.TryGetValue(modId, out Entry e)) return e;

            e = null;
            foreach (string name in Names)
            {
                string text;
                try { 
                    text = ModHelper.ReadModFileText(modId, name); 
                }
                catch (Exception ex) { 
                    Log.Error("package file", modId + " · " + name + ": " + ex.Message);
                    continue; 
                }

                if (string.IsNullOrEmpty(text)) continue;
                
                try {
                    e = new Entry { name = name, json = JObject.Parse(text) };
                }
                catch (Exception ex) {
                    Log.Error("package file", modId + " · " + name + ": " + ex.GetType().Name + ": " + ex.Message);
                }
                break;   // 找到第一个存在的文件就停（解析失败也不再退到旧名，免得用了过时的那份）
            }
            read[modId] = e;
            return e;
        }
    }
}
