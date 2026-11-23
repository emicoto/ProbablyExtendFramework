// 一些哪个位置都可能用到的小工具。
using System;
using System.Collections.Generic;

namespace PEFramework
{
   internal static class PUtils
   {
      internal static string FormatArgs(List<object> args)
      {
         if (args == null || args.Count == 0) return "";
         
         var parts = new string[args.Count];
         for(int i = 0; i < args.Count; i++)
         {
            parts[i] = FormatValue(args[i]);
         }

         return " [" + string.Join(", ", parts) + "]";
      }

      internal static string FormatValue(object val, int depth = 0)
      {
         if (val == null) return "null";
         if (val is string s) return $"\"{s}\"";
         if (val is char c) return $"'{c}'";

         // if any enumerable
         if (val is System.Collections.IEnumerable seq)
         {
            if (depth > 2) return "[...]"; // prevent infinitie resursion;

            var items = new List<string>();
            int count = 0;

            foreach (var item in seq)
            {
               if (count++ >= 10 ) { items.Add("..."); break;} //prevent infinitie
               items.Add(FormatValue(item, depth + 1));
            }

            return "[" + string.Join(", ", items) + "]";
         }

         if (val is UnityEngine.Object uObj)
         {
            return uObj ? $"{uObj.GetType().Name}({uObj.name})" : "null(Destroyed)";
         }

         return val.ToString();
      }
   }
}