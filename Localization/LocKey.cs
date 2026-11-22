// Claude's Note: 取文本的入口。谁调就读谁的文件夹：BroodMeme 调 LocKey.Get("tips", "feedHint.1") 读 BroodMeme 文件夹下
//   content/text/tips_<语言>.json 里的 feedHint.1；框架自己调就读框架文件夹下的。按调用方的程序集认 mod
//   （Assembly.GetCallingAssembly），所以这里的方法都标了不内联——内联了就认成调用方的调用方。
//   帮别的 mod 取文本（工具库、前置库）时用 For(modId)，不靠自动认。
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace ProbablyExtendFramework
{
    public static class LocKey
    {
        /// <summary>取一条文本：调用方 mod 文件夹下 content/text/&lt;field&gt;_&lt;语言&gt;.json 里的 keyPath（点连起来，如 "feedHint.1"）。
        /// {0} {1} 换成 args。当前语言、它的别名、英文都没有时返回 keyPath。</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Get(string field, string keyPath, params object[] args)
        {
            return Localization.Get(Localization.ModOf(Assembly.GetCallingAssembly()), field, keyPath, args);
        }

        /// <summary>取不分字段的文本：content/text/&lt;语言&gt;.json。</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string Get(string keyPath)
        {
            return Localization.Get(Localization.ModOf(Assembly.GetCallingAssembly()), "", keyPath, null);
        }

        /// <summary>取一整组：keyPath 下面的全部文本，按文件里的顺序（如 "feedHint" → feedHint.1、feedHint.2…）。
        /// keyPath 指向单条文本时返回只有它一条的组；找不到返回空组。</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static IReadOnlyList<string> Group(string field, string keyPath)
        {
            return Localization.Group(Localization.ModOf(Assembly.GetCallingAssembly()), field, keyPath);
        }

        /// <summary>调用方 mod 有没有这条文本或这个组（任何一种回退语言里有就算）。</summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool Has(string field, string keyPath)
        {
            return Localization.Has(Localization.ModOf(Assembly.GetCallingAssembly()), field, keyPath);
        }

        /// <summary>指定 mod 的文本本（替别的 mod 取文本时用）。</summary>
        public static TextBook For(string modId) { return new TextBook(modId); }

        /// <summary>现在的语言回退链（小写），例如 zh → zh-cn, zh-hans, zh, zh-sg, en。</summary>
        public static IList<string> Languages => Localization.Chain;

        /// <summary>玩家换了游戏语言（文本已经按新语言取）。界面据此重画文字。</summary>
        public static event Action Changed
        {
            add { Localization.Changed += value; }
            remove { Localization.Changed -= value; }
        }
    }
}
