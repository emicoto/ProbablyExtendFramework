// Claude's Note: PEFramework › Log —— 写日志的唯一入口，和入口同一层，所有节点都可以用。
//   只管“写”：普通信息、警告、出错、耗时。每写一笔发一个通知，记账、统计、出报告是 Dev/Helper 的事（它在顶层订阅这里）。
//   同一处的同一种错要不要再写进日志，问记账员（Recorder 插槽）：记账员在，就由它判断“第一次见”才写，之后只累加次数；
//   记账员不在（启动最早期、或者 Helper 没装上），每次都写。
using System;
using System.Collections.Generic;
using PEFramework;
using UnityEngine.Diagnostics;

namespace PEFramework
{
    internal static class Log
    {
        /// <summary>主线程上超过这么多毫秒的步骤才算“慢”（一帧约 16 ms）。</summary>
        internal const float SlowMs = 12f;

        private static ModLog log;

        // ── 通知与插槽（由 Dev/Helper 订阅 / 填） ──
        /// <summary>每写进日志一行通知一次（调试面板据此留底）。</summary>
        internal static event Action<string> Written;
        /// <summary>记账员：记一次出错，返回 true = 这一处第一次见这种错，要写进日志。</summary>
        internal static Func<string, string, bool> ErrorRecorder;
        /// <summary>记账员：记一次慢步骤（毫秒），返回 true = 要写进日志。</summary>
        internal static Func<string, float, bool> SlowRecorder;

        internal static void Init(ModManifest manifest) { log = new ModLog(manifest); }

        internal static void Info(string message) { log?.Log(message); Written?.Invoke(message); }
        internal static void Warn(string message) { log?.Warning(message); Written?.Invoke("! " + message); }

        /// <summary>记一次出错。where = 哪一处（固定的短名，如 "hook SpriteDict.GetSprite"）。</summary>
        internal static void Error(string where, Exception ex, List<object> args = null) { 
            Error( where, 
            $"{ex.GetType().Name} : ${ex.Message}" 
            + (args == null ? "" : $"ARGS:{PUtils.FormatArgs(args)}") 
            + $"\nSTACK TRACE:\n ${ex.StackTrace}"
            );
        }

        internal static void Error(string where, string message, List<object> args = null)
        {
            bool write = true;
            try { 
                if (ErrorRecorder != null) write = ErrorRecorder(where, message); 
            }
            catch { /* 记账员自己出错时照常写日志 */ }

            if (write)
            {   Warn(
                $"{where} failed: {message}" 
                + (args == null ? "" : $"\n{PUtils.FormatArgs(args)}")
                );
            }
        }

        /// <summary>现在的时钟（秒）。计时：var t = Log.Now; …; Log.Took("做什么", t);</summary>
        internal static float Now => UnityEngine.Time.realtimeSinceStartup;

        /// <summary>记一步的耗时（startedAt = 开始时的 Log.Now）。不到 SlowMs 的不记。</summary>
        internal static void Took(string what, float startedAt)
        {
            float ms = (UnityEngine.Time.realtimeSinceStartup - startedAt) * 1000f;

            if (ms < SlowMs) return;

            bool write = true;

            try { 
                if (SlowRecorder != null) write = SlowRecorder(what, ms); 
            }
            catch { }
            if (write) Info($"slow step: {what} took {ms:0}ms");
        }

        internal static void Shutdown() { ErrorRecorder = null; SlowRecorder = null; Written = null; }
    }
}
