// Claude's Note: 指定 mod 的文本本（LocKey.For(modId)）：替别的 mod 取文本时用，不按调用方自动认。
using System.Collections.Generic;

namespace ProbablyExtendFramework
{
    public sealed class TextBook
    {
        /// <summary>这本文本属于哪个 mod（文本从它的文件夹里读）。</summary>
        public string ModId { get; }

        internal TextBook(string modId) { ModId = modId ?? ""; }

        /// <summary>同 LocKey.Get，只是读的是 ModId 的文件夹。</summary>
        public string Get(string field, string keyPath, params object[] args) { return Localization.Get(ModId, field, keyPath, args); }

        /// <summary>同 LocKey.Group。</summary>
        public IReadOnlyList<string> Group(string field, string keyPath) { return Localization.Group(ModId, field, keyPath); }

        public bool Has(string field, string keyPath) { return Localization.Has(ModId, field, keyPath); }
    }
}
