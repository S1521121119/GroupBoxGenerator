//=============================================================================================================================
//
//                                                  EDIT HISTORY FOR MODULE
//
//  This section contains comments describing changes made to the module.
//  Notice that changes are listed in chronological order.
//
//  when            ver             who                     what, where, why
//  ----------      ----------      ----------------        -------------------------------------------------------------------
//  2026-11-26      0.00.001        Jeff.WK.Lin             Create
//  2026-12-04      0.00.002        Jeff.WK.Lin             Share Option block read/write between Bool and Enum
//
//=============================================================================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// 結構化註解的共用解析工具。只服務本資料夾內的類別。
    /// <para>
    /// 傳入的註解行可含或不含 <c>;</c> 前綴（IniParser 給的已去掉前綴），
    /// 但前綴之後的縮排必須保留——續行與 Option 逐項說明靠它辨識。
    /// </para>
    /// </summary>
    internal static class ConfigCommentCodec
    {
        /// <summary>預設值標記，標在逐值說明文字的最前面，如 <c>One : (*)One stop bit.</c>。</summary>
        internal const string DefaultMark = "(*)";

        /// <summary>Bool 的候選值與輸出順序（<c>true</c> 在前）。</summary>
        internal static readonly string[] BoolValues = { "true", "false" };

        /// <summary>規範定義的八個區塊標頭。</summary>
        private static readonly string[] _headerNames =
            { "Name", "Description", "Type", "Option", "Min", "Max", "Visible", "ReadOnly" };

        /// <summary>區塊標頭行：八個關鍵字之一，緊接一個冒號。</summary>
        private static readonly Regex _headerPattern = new Regex(
            @"^(" + string.Join("|", _headerNames) + @")\s*:(.*)$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>長得像區塊標頭的行（<c>識別字:</c>），用於偵測規範外的區塊。</summary>
        private static readonly Regex _headerLikePattern = new Regex(@"^([A-Za-z_]\w*)\s*:", RegexOptions.Compiled);

        /// <summary>結構化註解 <c>Option</c> 區塊裡的 <c>{a|b|c}</c>。</summary>
        private static readonly Regex _optionPattern = new Regex(@"\{([^{}]*)\}", RegexOptions.Compiled);

        /// <summary>非結構化註解裡的 <c>{a|b|c}</c>，至少要有一個 <c>|</c> 才算。</summary>
        private static readonly Regex _inlineOptionPattern = new Regex(@"\{([^{}]*\|[^{}]*)\}", RegexOptions.Compiled);

        /// <summary>行首的 <c>;</c> 前綴，可能有多個。</summary>
        private static readonly Regex _commentPrefix = new Regex(@"^\s*;+", RegexOptions.Compiled);

        #region Structured comment

        /// <summary>
        /// 去掉 <c>;</c> 前綴與行尾空白，但<b>保留</b>前綴之後的縮排。
        /// </summary>
        internal static IList<string> Strip(IEnumerable<string> rawComments)
        {
            var result = new List<string>();
            if (rawComments == null) return result;

            foreach (var line in rawComments)
            {
                if (line == null) continue;
                result.Add(_commentPrefix.Replace(line, string.Empty).TrimEnd());
            }
            return result;
        }

        /// <summary>
        /// 判斷是否為結構化註解：第一行非空白行必須是 <c>Name:</c>。
        /// </summary>
        internal static bool IsStructured(IList<string> lines)
        {
            foreach (var line in lines)
            {
                if (line.Trim().Length == 0) continue;
                var match = _headerPattern.Match(line.Trim());
                return match.Success && string.Equals(match.Groups[1].Value, "Name", StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        /// <summary>
        /// 依標頭把註解切成區塊。標頭行本身的值與其後的續行都併進同一塊，以換行分隔。
        /// <para>
        /// <c>Option</c> 區塊內的逐項說明若候選值剛好與關鍵字同名（如 <c>{Min|Max}</c> 底下的 <c>;   Max : 上限</c>），
        /// 以「縮排比 <c>Option:</c> 那行深」判定為續行。
        /// </para>
        /// <para>
        /// 結構警告：續行縮排不深於所屬區塊標頭、又長得像 <c>識別字:</c> 時，視為疑似規範外的區塊，
        /// 寫進 <paramref name="warnings"/>，內容仍照規範當續行處理。重複的區塊以後寫的為準，同樣記警告。
        /// </para>
        /// </summary>
        internal static ConfigCommentBlocks SplitBlocks(IList<string> lines, IList<string> warnings)
        {
            var blocks = new ConfigCommentBlocks();
            var current = (string)null;
            var currentIndent = 0;
            var builder = new StringBuilder();
            var candidates = new HashSet<string>(StringComparer.Ordinal);

            foreach (var line in lines)
            {
                var text = line.Trim();
                if (text.Length == 0) continue;

                var match = _headerPattern.Match(text);
                if (match.Success && !IsOptionEntry(current, match, line, currentIndent, candidates))
                {
                    Flush(blocks, current, builder, warnings);
                    current = Canonical(match.Groups[1].Value);
                    currentIndent = IndentOf(line);

                    var inline = match.Groups[2].Value.Trim();
                    if (inline.Length > 0) builder.Append(inline);

                    candidates.Clear();
                    if (IsOptionBlock(current)) CollectCandidates(inline, candidates);
                    continue;
                }

                if (current == null) continue;

                if (IndentOf(line) <= currentIndent)
                {
                    var suspect = _headerLikePattern.Match(text);
                    if (suspect.Success)
                    {
                        warnings.Add(string.Format("suspected unknown block '{0}', read as part of '{1}'",
                            suspect.Groups[1].Value, current));
                    }
                }

                if (builder.Length > 0) builder.Append("\r\n");
                builder.Append(text);

                if (IsOptionBlock(current)) CollectCandidates(text, candidates);
            }

            Flush(blocks, current, builder, warnings);
            return blocks;
        }

        /// <summary>
        /// 把 <c>Option</c> 區塊拆成候選值清單與逐項說明（候選值 → 說明，順序即書寫順序）。
        /// 認不出來的行記進 <paramref name="warnings"/>。
        /// </summary>
        internal static void ReadOptionBlock(string block, IList<string> values,
            IList<KeyValuePair<string, string>> descriptions, IList<string> warnings)
        {
            foreach (var line in SplitLines(block))
            {
                if (TryParseOptionList(line, values)) continue;

                if (TryParseValueLine(line, out string value, out string description))
                    descriptions.Add(new KeyValuePair<string, string>(value, description));
                else
                    warnings.Add(string.Format("unexpected line in Option block: '{0}'", line));
            }

            if (values.Count == 0) warnings.Add("Option block has no {a|b|c} list");
        }

        /// <summary>
        /// 從 <c>Option</c> 區塊的一行抓出 <c>{a|b|c}</c> 候選值。只有以 <c>{</c> 開頭的行是候選清單，
        /// 說明文字裡的大括號不算。
        /// </summary>
        /// <returns>該行是候選清單時回傳 <c>true</c>（即使大括號內是空的）。</returns>
        internal static bool TryParseOptionList(string line, IList<string> options)
        {
            var match = _optionPattern.Match(line.Trim());
            if (match.Success && match.Index != 0) return false;
            if (!match.Success) return false;

            foreach (var raw in match.Groups[1].Value.Split('|'))
            {
                var option = raw.Trim();
                if (option.Length > 0 && !options.Contains(option)) options.Add(option);
            }
            return true;
        }

        /// <summary>把一行 <c>值 : 說明</c> 拆開；沒有冒號或冒號前是空的就回傳 <c>false</c>。</summary>
        internal static bool TryParseValueLine(string line, out string value, out string description)
        {
            value = null;
            description = null;
            if (string.IsNullOrEmpty(line)) return false;

            var separator = line.IndexOf(':');
            if (separator < 0) return false;

            value = line.Substring(0, separator).Trim();
            description = line.Substring(separator + 1).Trim();
            return value.Length > 0;
        }

        /// <summary>
        /// 拿掉說明文字最前面的 <see cref="DefaultMark"/>。
        /// </summary>
        /// <param name="description">原始說明文字。</param>
        /// <param name="isDefault">有標記時為 <c>true</c>。</param>
        /// <returns>去掉標記後的說明文字。</returns>
        internal static string StripDefaultMark(string description, out bool isDefault)
        {
            var text = description ?? string.Empty;
            isDefault = text.StartsWith(DefaultMark, StringComparison.Ordinal);
            return isDefault ? text.Substring(DefaultMark.Length).Trim() : text;
        }

        /// <summary>依 <paramref name="isDefault"/> 在說明文字前面補上 <see cref="DefaultMark"/>。</summary>
        internal static string WithDefaultMark(string description, bool isDefault)
        {
            return isDefault ? DefaultMark + (description ?? string.Empty) : (description ?? string.Empty);
        }

        /// <summary>
        /// 寫出 <c>Option</c> 區塊：<c>Option: {a|b|c}</c> 與逐值說明行（<c>值 : 說明</c>）。
        /// 冒號垂直對齊：值補空白到最長那一個，再空一格接冒號。
        /// </summary>
        internal static void EmitOptionBlock(IList<string> values, Func<string, string> describe, IList<string> lines)
        {
            lines.Add(" Option: {" + string.Join("|", values) + "}");

            var width = 0;
            foreach (var value in values) width = Math.Max(width, value.Length);

            foreach (var value in values)
            {
                lines.Add(("   " + value.PadRight(width) + " : " + describe(value)).TrimEnd());
            }
        }

        #endregion Structured comment

        #region Unstructured comment

        /// <summary>
        /// 清理非結構化註解：去掉 <c>;</c> 前綴與前後空白、略過空行，多行以 CRLF 併接。
        /// </summary>
        internal static string CleanComments(IEnumerable<string> comments)
        {
            if (comments == null) return string.Empty;

            var builder = new StringBuilder();
            foreach (var line in comments)
            {
                if (line == null) continue;
                var text = _commentPrefix.Replace(line, string.Empty).Trim();
                if (text.Length == 0) continue;

                if (builder.Length > 0) builder.Append("\r\n");
                builder.Append(text);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 從非結構化註解中抽出 <c>{a|b|c}</c> 候選值，並就地把該片段從註解移除。
        /// </summary>
        internal static IList<string> ExtractInlineOptions(ref string comment)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(comment)) return result;

            var match = _inlineOptionPattern.Match(comment);
            if (!match.Success) return result;

            foreach (var raw in match.Groups[1].Value.Split('|'))
            {
                var candidate = raw.Trim();
                if (candidate.Length > 0 && !result.Contains(candidate)) result.Add(candidate);
            }

            comment = Regex.Replace(comment.Remove(match.Index, match.Length), @"[ \t]{2,}", " ").Trim();
            return result;
        }

        /// <summary>
        /// 由候選清單與值推斷型別，順序為 Enum → Bool → Int → Double → Text。
        /// <para>
        /// Bool 只認 <c>true</c>／<c>false</c>（不分大小寫）。<c>0</c>／<c>1</c> 不算，否則等級值永遠推不出 Int。
        /// </para>
        /// </summary>
        internal static ConfigKind InferKind(string value, bool hasOptions)
        {
            if (hasOptions) return ConfigKind.Enum;

            var text = (value ?? string.Empty).Trim();
            if (string.Equals(text, "true", StringComparison.OrdinalIgnoreCase)
                || string.Equals(text, "false", StringComparison.OrdinalIgnoreCase))
                return ConfigKind.Bool;
            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return ConfigKind.Int;

            if (TryParseDouble(text, out double _)) return ConfigKind.Double;

            return ConfigKind.Text;
        }

        #endregion Unstructured comment

        #region Text and number helpers

        /// <summary>
        /// 解析 <c>; Type:</c> 的值。只接受 <see cref="ConfigKind"/> 的成員名稱（不分大小寫），數字不算。
        /// </summary>
        internal static bool TryParseKind(string text, out ConfigKind kind)
        {
            kind = ConfigKind.Text;
            if (string.IsNullOrWhiteSpace(text)) return false;

            var trimmed = text.Trim();
            foreach (var name in Enum.GetNames(typeof(ConfigKind)))
            {
                if (string.Equals(name, trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    kind = (ConfigKind)Enum.Parse(typeof(ConfigKind), name);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 解析 <c>Visible</c>／<c>ReadOnly</c> 的旗標值：true/false/yes/no/1/0，不分大小寫。
        /// </summary>
        internal static bool TryParseFlag(string text, out bool value)
        {
            value = false;
            if (string.IsNullOrWhiteSpace(text)) return false;

            switch (text.Trim().ToLowerInvariant())
            {
                case "true":
                case "yes":
                case "1":
                    value = true;
                    return true;

                case "false":
                case "no":
                case "0":
                    value = false;
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>以固定文化解析有限的浮點數；<c>NaN</c> 與無限大不算。</summary>
        internal static bool TryParseDouble(string text, out double value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(text)) return false;

            return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                && !double.IsNaN(value) && !double.IsInfinity(value);
        }

        /// <summary>
        /// 解析 <c>Min</c>／<c>Max</c> 邊界。<c>Inf</c>、<c>-Inf</c>、<c>+Inf</c>、<c>Infinity</c>、<c>-Infinity</c> 代表沒有限制，
        /// 回傳 <c>true</c> 且 <paramref name="value"/> 為 <c>null</c>。
        /// </summary>
        internal static bool TryParseBound(string text, out double? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(text)) return false;

            var trimmed = text.Trim();
            if (string.Equals(trimmed, "Inf", StringComparison.OrdinalIgnoreCase)
                || string.Equals(trimmed, "+Inf", StringComparison.OrdinalIgnoreCase)
                || string.Equals(trimmed, "-Inf", StringComparison.OrdinalIgnoreCase)
                || string.Equals(trimmed, "Infinity", StringComparison.OrdinalIgnoreCase)
                || string.Equals(trimmed, "-Infinity", StringComparison.OrdinalIgnoreCase))
                return true;

            if (!TryParseDouble(trimmed, out double number)) return false;
            value = number;
            return true;
        }

        /// <summary>以固定文化、可往返的格式輸出浮點數（如 <c>3.14</c>、<c>1E-20</c>）。</summary>
        internal static string FormatDouble(double value)
        {
            return value.ToString("R", CultureInfo.InvariantCulture);
        }

        /// <summary>取多行文字的第一行，供單值區塊使用。</summary>
        internal static string FirstLine(string text)
        {
            var lines = SplitLines(text);
            return lines.Count == 0 ? string.Empty : lines[0];
        }

        /// <summary>把文字切成行，去掉空行與前後空白。</summary>
        internal static IList<string> SplitLines(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text)) return result;

            foreach (var raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                var line = raw.Trim();
                if (line.Length > 0) result.Add(line);
            }
            return result;
        }

        #endregion Text and number helpers

        #region Private helpers

        /// <summary>把標頭關鍵字統一成規範的大小寫（如 <c>type</c> → <c>Type</c>）。</summary>
        private static string Canonical(string header)
        {
            foreach (var name in _headerNames)
            {
                if (string.Equals(name, header, StringComparison.OrdinalIgnoreCase)) return name;
            }
            return header;
        }

        /// <summary>
        /// 判斷一行長得像標頭的行，其實是不是 <c>Option</c> 區塊的逐項說明：
        /// 目前在 <c>Option</c> 區塊、關鍵字正好是候選值之一，且縮排比 <c>Option:</c> 那行深。
        /// </summary>
        private static bool IsOptionEntry(string current, Match header, string line, int optionIndent, ICollection<string> candidates)
        {
            if (!IsOptionBlock(current)) return false;
            if (!candidates.Contains(header.Groups[1].Value)) return false;
            return IndentOf(line) > optionIndent;
        }

        /// <summary>目前區塊是否為 <c>Option</c>。</summary>
        private static bool IsOptionBlock(string current)
        {
            return string.Equals(current, "Option", StringComparison.Ordinal);
        }

        /// <summary>把一行裡 <c>{a|b|c}</c> 的候選值收進集合，供辨識逐項說明使用。</summary>
        private static void CollectCandidates(string text, ICollection<string> candidates)
        {
            var options = new List<string>();
            if (!TryParseOptionList(text, options)) return;
            foreach (var option in options.Where(x => !candidates.Contains(x))) candidates.Add(option);
        }

        /// <summary>行首空白字元數（已去掉 <c>;</c> 前綴）。</summary>
        private static int IndentOf(string line)
        {
            var count = 0;
            while (count < line.Length && char.IsWhiteSpace(line[count])) count++;
            return count;
        }

        /// <summary>把累積中的區塊內容收進集合並清空緩衝；重複的區塊記警告，後寫的為準。</summary>
        private static void Flush(ConfigCommentBlocks blocks, string key, StringBuilder builder, IList<string> warnings)
        {
            if (key != null)
            {
                if (blocks.Contains(key))
                    warnings.Add(string.Format("duplicate block '{0}', the later one wins", key));
                blocks.Set(key, builder.ToString());
            }
            builder.Length = 0;
        }

        #endregion Private helpers
    }

    /// <summary>
    /// <see cref="ConfigCommentCodec.SplitBlocks"/> 切出的區塊：區塊名稱（不分大小寫）→ 內容（多行以 CRLF 分隔）。
    /// </summary>
    internal sealed class ConfigCommentBlocks
    {
        private readonly Dictionary<string, string> _blocks =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>是否寫了這個區塊。</summary>
        internal bool Contains(string name)
        {
            return _blocks.ContainsKey(name);
        }

        /// <summary>取區塊內容。</summary>
        internal bool TryGet(string name, out string text)
        {
            return _blocks.TryGetValue(name, out text);
        }

        /// <summary>取區塊的第一行；沒寫這個區塊時回傳 <c>null</c>。</summary>
        internal string FirstLine(string name)
        {
            return _blocks.TryGetValue(name, out string text) ? ConfigCommentCodec.FirstLine(text) : null;
        }

        /// <summary>設定區塊內容。</summary>
        internal void Set(string name, string text)
        {
            _blocks[name] = text ?? string.Empty;
        }
    }
}