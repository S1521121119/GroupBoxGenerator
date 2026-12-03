using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace GroupBoxGenerator.Ini
{
    /// <summary>
    /// 在 ini 原文中替換或移除單一 Section，其他文字原樣保留。
    /// </summary>
    public static class IniSectionText
    {
        private static readonly Regex _headerPattern = new Regex(@"^\s*\[(.+?)\]\s*$", RegexOptions.Compiled);

        /// <summary>
        /// 以 <paramref name="sectionIni"/> 取代第一個名稱相符的 Section。
        /// <para>
        /// 範圍從 Section 上方的註解到它最後一行內容；之後的空行與註解屬於下一個 Section，不動。
        /// 與 Section 隔著空行的上方註解（parser 也算給本 Section）沒被改過時原地保留，改過才一併取代。
        /// </para>
        /// </summary>
        /// <param name="text">ini 原文。</param>
        /// <param name="sectionName">要取代的 Section 名稱。</param>
        /// <param name="sectionIni">該 Section 的新內容。</param>
        /// <param name="result">成功時為新全文，否則為原文。</param>
        /// <returns>找到 Section 時為 <c>true</c>。</returns>
        public static bool TryReplace(string text, string sectionName, string sectionIni, out string result)
        {
            result = text;
            if (string.IsNullOrEmpty(text) || sectionIni == null) return false;

            var newLine = text.Contains("\r\n") ? "\r\n" : "\n";
            var lines = SplitLines(text);

            var header = lines.FindIndex(x => IsHeaderOf(x, sectionName));
            if (header < 0) return false;

            var end = FindSectionEnd(lines, header);
            var start = FindSectionStart(lines, header);

            var replacement = SplitLines(sectionIni.TrimEnd('\r', '\n'));

            var detached = new List<int>();
            for (var i = start - 1; i >= 0 && (IsBlank(lines[i]) || IsComment(lines[i])); i--)
            {
                if (IsParserComment(lines[i]) && CommentText(lines[i]).Length > 0) detached.Insert(0, i);
            }

            if (detached.Count > 0)
            {
                var kept = replacement.Take(detached.Count).ToList();
                var unchanged = kept.Count == detached.Count
                    && kept.All(IsParserComment)
                    && kept.Select(CommentText).SequenceEqual(detached.Select(i => CommentText(lines[i])));

                if (unchanged) replacement.RemoveRange(0, detached.Count);
                else start = detached[0];
            }

            lines.RemoveRange(start, end - start);
            lines.InsertRange(start, replacement);
            result = string.Join(newLine, lines);
            return true;
        }

        /// <summary>
        /// 移除第一個名稱相符的 Section。
        /// <para>
        /// 範圍從緊貼 Section 上方的註解到它最後一行內容；之後的註解屬於下一個 Section，
        /// 隔著空行的上方註解（例如檔頭說明）也原地保留。移除後相接的多餘空行一併去掉。
        /// </para>
        /// </summary>
        /// <param name="text">ini 原文。</param>
        /// <param name="sectionName">要移除的 Section 名稱。</param>
        /// <param name="result">成功時為新全文，否則為原文。</param>
        /// <returns>找到 Section 時為 <c>true</c>。</returns>
        public static bool TryRemove(string text, string sectionName, out string result)
        {
            result = text;
            if (string.IsNullOrEmpty(text)) return false;

            var newLine = text.Contains("\r\n") ? "\r\n" : "\n";
            var lines = SplitLines(text);

            var header = lines.FindIndex(x => IsHeaderOf(x, sectionName));
            if (header < 0) return false;

            var end = FindSectionEnd(lines, header);
            var start = FindSectionStart(lines, header);
            lines.RemoveRange(start, end - start);

            if (start == 0 || IsBlank(lines[start - 1]))
            {
                while (start < lines.Count && IsBlank(lines[start])) lines.RemoveAt(start);
            }

            result = string.Join(newLine, lines);
            return true;
        }

        // Section 最後一行內容的下一行；尾端的空行與註解不算
        private static int FindSectionEnd(List<string> lines, int header)
        {
            var end = lines.FindIndex(header + 1, x => _headerPattern.IsMatch(x));
            if (end < 0) end = lines.Count;
            while (end > header + 1 && (IsBlank(lines[end - 1]) || IsComment(lines[end - 1]))) end--;
            return end;
        }

        // 含緊貼標頭上方註解的起始行
        private static int FindSectionStart(List<string> lines, int header)
        {
            var start = header;
            while (start > 0 && IsParserComment(lines[start - 1])) start--;
            return start;
        }

        private static List<string> SplitLines(string text)
        {
            return text.Replace("\r\n", "\n").Split('\n').ToList();
        }

        private static bool IsHeaderOf(string line, string sectionName)
        {
            var match = _headerPattern.Match(line);
            return match.Success && string.Equals(match.Groups[1].Value.Trim(), sectionName, StringComparison.Ordinal);
        }

        private static bool IsBlank(string line)
        {
            return line.Trim().Length == 0;
        }

        private static bool IsComment(string line)
        {
            return IsParserComment(line) || line.TrimStart().StartsWith("#", StringComparison.Ordinal);
        }

        // parser 只認 ';' 為註解
        private static bool IsParserComment(string line)
        {
            return line.TrimStart().StartsWith(";", StringComparison.Ordinal);
        }

        private static string CommentText(string line)
        {
            return line.TrimStart().TrimStart(';').Trim();
        }
    }
}