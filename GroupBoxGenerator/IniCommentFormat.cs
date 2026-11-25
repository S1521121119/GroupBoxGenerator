using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace GroupBoxGenerator
{
    /// <summary>
    /// ini Key 註解的結構化格式，讀寫兩個方向都在這裡。
    /// <para>
    /// 格式如下，區塊順序固定，除 <c>Name</c> 與 <c>Type</c> 外都是有才寫：
    /// </para>
    /// <code>
    /// ; Name: Station Id
    /// ; Description:
    /// ;   工站編號
    /// ; Type: Int
    /// ; Option: {FCT|RUNIN|AFT}
    /// ;   FCT   : 功能測試
    /// ;   RUNIN : 燒機測試
    /// ; Min: 1
    /// ; Max: 99
    /// ; Visible: False
    /// ; Enable: False
    /// </code>
    /// <para>
    /// <c>Visible</c>／<c>Enable</c> 預設為 <c>True</c>，只有 <c>False</c> 時才寫。
    /// </para>
    /// <para>
    /// 認得出這個格式就照它走（含 <c>Type</c> 與 <c>Min</c>/<c>Max</c>），認不出來才退回值推斷。
    /// 因此 ini → Analysis → ToPlain → ini 是穩定的：手動改過的型別不會在下一次 Analysis 被推斷蓋掉。
    /// </para>
    /// </summary>
    public static class IniCommentFormat
    {
        /// <summary>區塊標頭。續行是「不符合這個樣式」的其餘行。</summary>
        private static readonly Regex HeaderPattern = new Regex(
            @"^(Name|Description|Type|Option|Min|Max|Visible|Enable)\s*:(.*)$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        /// <summary>從 <c>Option:</c> 的值裡抓 <c>{a|b|c}</c>。</summary>
        private static readonly Regex OptionPattern = new Regex(@"\{([^{}]*)\}", RegexOptions.Compiled);

        /// <summary>行首的 <c>;</c> 前綴，可能有多個。</summary>
        private static readonly Regex CommentPrefix = new Regex(@"^\s*;+", RegexOptions.Compiled);

        /// <summary>Bool 逐值說明的值與輸出順序（<c>false</c> 在前）。</summary>
        private static readonly string[] BoolValues = { "false", "true" };

        /// <summary>預設值標記，標在逐值說明文字的最前面，如 <c>One : (*)One stop bit.</c>。</summary>
        private const string DefaultMark = "(*)";

        /// <summary>
        /// 嘗試把註解當成結構化格式解析，認得出來就把內容填進 <paramref name="target"/>。
        /// <para>
        /// 只填註解裡實際寫了的區塊。哪些區塊缺席由回傳值說明，呼叫端據以補上推斷值與預設邊界。
        /// </para>
        /// </summary>
        /// <param name="rawComments">ini 解析器給的原始註解行（含 <c>;</c> 前綴）。</param>
        /// <param name="target">要填入的 Key。非結構化時完全不動它。</param>
        /// <returns>解析結果，說明認不認得以及各區塊是否出現。</returns>
        public static IniCommentParseResult Parse(IEnumerable<string> rawComments, KeyModel target)
        {
            var result = new IniCommentParseResult();

            var lines = Strip(rawComments);
            if (!IsStructured(lines)) return result;

            result.Structured = true;
            var blocks = SplitBlocks(lines);

            string name;
            if (blocks.TryGetValue("Name", out name)) target.Name = FirstLine(name);

            string description;
            if (blocks.TryGetValue("Description", out description)) target.Description = description.Trim();

            string typeText;
            if (blocks.TryGetValue("Type", out typeText))
            {
                ValueKind kind;
                if (Enum.TryParse(FirstLine(typeText), true, out kind))
                {
                    target.Kind = kind;
                    result.KindSpecified = true;
                    if (kind == ValueKind.Bool) ApplyBoolDescriptions(typeText, target);
                }
            }

            string optionText;
            if (blocks.TryGetValue("Option", out optionText)) ApplyOptions(optionText, target);

            string minText;
            double bound;
            if (blocks.TryGetValue("Min", out minText) && KindRules.TryParseBound(FirstLine(minText), out bound))
            {
                target.Min = bound;
                result.MinSpecified = true;
            }

            string maxText;
            if (blocks.TryGetValue("Max", out maxText) && KindRules.TryParseBound(FirstLine(maxText), out bound))
            {
                target.Max = bound;
                result.MaxSpecified = true;
            }

            // 讀不出來的值等同沒寫，維持 KeyModel 的預設 True。
            string visibleText;
            bool flag;
            if (blocks.TryGetValue("Visible", out visibleText) && ScriptValidator.TryParseBool(FirstLine(visibleText), out flag))
                target.Visible = flag;

            string enableText;
            if (blocks.TryGetValue("Enable", out enableText) && ScriptValidator.TryParseBool(FirstLine(enableText), out flag))
                target.Enabled = flag;

            return result;
        }

        /// <summary>
        /// 把 Key 寫成結構化註解行（含 <c>;</c> 前綴）。
        /// </summary>
        /// <param name="key">來源 Key。</param>
        /// <returns>註解行，順序即輸出順序。</returns>
        public static IEnumerable<string> Emit(KeyModel key)
        {
            var lines = new List<string>();

            lines.Add("; Name: " + (key.Name ?? string.Empty));

            if (!string.IsNullOrEmpty(key.Description))
            {
                lines.Add("; Description: ");
                foreach (var line in SplitLines(key.Description)) lines.Add(";   " + line);
            }

            lines.Add("; Type: " + key.Kind);

            // Bool 不寫 Option，兩個值的說明行直接接在 Type 之後，false 在前；和 Enum 一樣沒有說明也照寫。
            if (key.Kind == ValueKind.Bool)
            {
                EmitValueLines(BoolValues, key.OptionDescriptions, lines);
            }

            if (KindRules.UsesOptions(key.Kind) && key.Options != null && key.Options.Count > 0)
            {
                lines.Add("; Option: {" + string.Join("|", key.Options) + "}");
                EmitValueLines(key.Options, key.OptionDescriptions, lines);
            }

            if (KindRules.UsesRange(key.Kind))
            {
                if (!KindRules.IsDefaultMin(key.Kind, key.Min)) lines.Add("; Min: " + KindRules.FormatBound(key.Min));
                if (!KindRules.IsDefaultMax(key.Kind, key.Max)) lines.Add("; Max: " + KindRules.FormatBound(key.Max));
            }

            if (!key.Visible) lines.Add("; Visible: False");
            if (!key.Enabled) lines.Add("; Enable: False");

            return lines;
        }

        /// <summary>
        /// 在預設值的說明前面標上 <see cref="DefaultMark"/>，供 Analysis 使用：以 ini 當下的值作為預設值。
        /// <para>
        /// 只處理 Enum 與 Bool。已經有任何一項標了 <see cref="DefaultMark"/> 就不動，尊重註解原本的寫法；
        /// 值不在候選裡（Enum）或讀不出布林（Bool）時也不標。
        /// </para>
        /// </summary>
        /// <param name="key">要標註的 Key，<see cref="KeyModel.Kind"/> 必須已經決定。</param>
        public static void MarkDefault(KeyModel key)
        {
            IList<string> values;
            string current;

            if (key.Kind == ValueKind.Enum)
            {
                values = key.Options ?? new List<string>();
                current = values.FirstOrDefault(x => string.Equals(x, key.Content, StringComparison.Ordinal))
                    ?? values.FirstOrDefault(x => string.Equals(x, key.Content, StringComparison.OrdinalIgnoreCase));
            }
            else if (key.Kind == ValueKind.Bool)
            {
                values = BoolValues;
                current = ScriptValidator.TryParseBool(key.Content, out bool flag) ? (flag ? "true" : "false") : null;
            }
            else
            {
                return;
            }

            if (current == null) return;
            if (key.OptionDescriptions == null) key.OptionDescriptions = new Dictionary<string, string>();

            string description;
            foreach (var value in values)
            {
                if (key.OptionDescriptions.TryGetValue(value, out description)
                    && description != null && description.StartsWith(DefaultMark, StringComparison.Ordinal))
                    return;
            }

            if (!key.OptionDescriptions.TryGetValue(current, out description)) description = string.Empty;
            key.OptionDescriptions[current] = DefaultMark + (description ?? string.Empty);
        }

        /// <summary>
        /// 寫出逐值說明行（<c>值 : 說明</c>）。冒號垂直對齊：值補空白到最長那一個，再空一格接冒號。
        /// </summary>
        private static void EmitValueLines(IList<string> values, IDictionary<string, string> descriptions, IList<string> lines)
        {
            var width = 0;
            foreach (var value in values) width = Math.Max(width, value.Length);

            foreach (var value in values)
            {
                string description;
                if (descriptions == null || !descriptions.TryGetValue(value, out description))
                    description = string.Empty;
                lines.Add((";   " + value.PadRight(width) + " : " + description).TrimEnd());
            }
        }

        /// <summary>
        /// 去掉 <c>;</c> 前綴與行尾空白，但<b>保留</b>前綴之後的縮排——續行靠它辨識。
        /// </summary>
        private static IList<string> Strip(IEnumerable<string> rawComments)
        {
            var result = new List<string>();
            if (rawComments == null) return result;

            foreach (var line in rawComments)
            {
                if (line == null) continue;
                result.Add(CommentPrefix.Replace(line, string.Empty).TrimEnd());
            }
            return result;
        }

        /// <summary>
        /// 判斷是否為結構化註解：第一行非空白行必須是 <c>Name:</c>。
        /// </summary>
        private static bool IsStructured(IList<string> lines)
        {
            foreach (var line in lines)
            {
                if (line.Trim().Length == 0) continue;
                var match = HeaderPattern.Match(line.Trim());
                return match.Success && string.Equals(match.Groups[1].Value, "Name", StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        /// <summary>
        /// 依標頭把註解切成區塊。標頭行本身的值與其後的續行都併進同一塊，以換行分隔。
        /// <para>
        /// <c>Option</c> 區塊內的逐項說明（<c>候選值: 說明</c>）若候選值剛好與關鍵字同名，
        /// 例如 <c>{Min|Max}</c> 底下的 <c>;   Max: 上限</c>，會長得跟標頭一模一樣。
        /// 此時以「縮排比 <c>Option:</c> 那行深」區分：縮排較深就是續行，否則才是新區塊。
        /// <see cref="Emit"/> 寫出的續行一律縮排較深，往返不受影響。
        /// </para>
        /// </summary>
        private static IDictionary<string, string> SplitBlocks(IList<string> lines)
        {
            var blocks = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var current = (string)null;
            var builder = new StringBuilder();
            var optionIndent = 0;
            var candidates = new HashSet<string>(StringComparer.Ordinal);

            foreach (var line in lines)
            {
                var text = line.Trim();
                var match = HeaderPattern.Match(text);
                if (match.Success && !IsOptionEntry(current, match, line, optionIndent, candidates))
                {
                    Flush(blocks, current, builder);
                    current = match.Groups[1].Value;
                    var inline = match.Groups[2].Value.Trim();
                    if (inline.Length > 0) builder.Append(inline);

                    if (IsOptionBlock(current))
                    {
                        optionIndent = IndentOf(line);
                        candidates.Clear();
                        CollectCandidates(inline, candidates);
                    }
                    continue;
                }

                if (current == null) continue;
                if (text.Length == 0) continue;
                if (builder.Length > 0) builder.Append("\r\n");
                builder.Append(text);

                if (IsOptionBlock(current)) CollectCandidates(text, candidates);
            }

            Flush(blocks, current, builder);
            return blocks;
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
            return string.Equals(current, "Option", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>把一行裡 <c>{a|b|c}</c> 的候選值收進集合，供辨識逐項說明使用。</summary>
        private static void CollectCandidates(string text, ICollection<string> candidates)
        {
            var match = OptionPattern.Match(text);
            if (!match.Success) return;

            foreach (var raw in match.Groups[1].Value.Split('|'))
            {
                var option = raw.Trim();
                if (option.Length > 0 && !candidates.Contains(option)) candidates.Add(option);
            }
        }

        /// <summary>行首空白字元數（已去掉 <c>;</c> 前綴）。</summary>
        private static int IndentOf(string line)
        {
            var count = 0;
            while (count < line.Length && char.IsWhiteSpace(line[count])) count++;
            return count;
        }

        /// <summary>把累積中的區塊內容收進字典並清空緩衝。</summary>
        private static void Flush(IDictionary<string, string> blocks, string key, StringBuilder builder)
        {
            if (key != null) blocks[key] = builder.ToString();
            builder.Length = 0;
        }

        /// <summary>
        /// 解析 <c>Option</c> 區塊：第一行的 <c>{a|b|c}</c> 是候選清單，其餘 <c>x: 說明</c> 是逐項說明。
        /// </summary>
        private static void ApplyOptions(string block, KeyModel target)
        {
            var options = new List<string>();
            var descriptions = new Dictionary<string, string>();

            foreach (var line in SplitLines(block))
            {
                var match = OptionPattern.Match(line);
                if (match.Success)
                {
                    foreach (var raw in match.Groups[1].Value.Split('|'))
                    {
                        var option = raw.Trim();
                        if (option.Length > 0 && !options.Contains(option)) options.Add(option);
                    }
                    continue;
                }

                ParseValueLine(line, descriptions);
            }

            target.Options = options;
            target.OptionDescriptions = descriptions;
        }

        /// <summary>
        /// 解析 <c>Type: Bool</c> 區塊的續行：<c>false : 說明</c>／<c>true : 說明</c>，存進
        /// <see cref="KeyModel.OptionDescriptions"/>，鍵一律為小寫 <c>false</c>／<c>true</c>。第一行是型別本身，跳過。
        /// </summary>
        private static void ApplyBoolDescriptions(string block, KeyModel target)
        {
            var parsed = new Dictionary<string, string>();
            var lines = SplitLines(block);
            for (var i = 1; i < lines.Count; i++) ParseValueLine(lines[i], parsed);

            var descriptions = new Dictionary<string, string>();
            foreach (var pair in parsed)
            {
                var value = pair.Key.ToLowerInvariant();
                if (Array.IndexOf(BoolValues, value) >= 0) descriptions[value] = pair.Value;
            }
            target.OptionDescriptions = descriptions;
        }

        /// <summary>把一行 <c>值 : 說明</c> 拆開存進字典；沒有冒號的行略過。</summary>
        private static void ParseValueLine(string line, IDictionary<string, string> descriptions)
        {
            var separator = line.IndexOf(':');
            if (separator < 0) return;

            var name = line.Substring(0, separator).Trim();
            if (name.Length > 0) descriptions[name] = line.Substring(separator + 1).Trim();
        }

        /// <summary>取多行文字的第一行，供單值區塊使用。</summary>
        private static string FirstLine(string text)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            var lines = SplitLines(text);
            return lines.Count == 0 ? string.Empty : lines[0];
        }

        /// <summary>把文字切成行，去掉空行與前後空白。</summary>
        private static IList<string> SplitLines(string text)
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
    }

    /// <summary>
    /// <see cref="IniCommentFormat.Parse"/> 的結果。
    /// <para>
    /// 區分「認不認得這個格式」與「認得但某個區塊沒寫」兩件事：後者要由呼叫端補推斷值，
    /// 若一律覆蓋就會把註解裡明寫的 <c>Min</c>/<c>Max</c> 洗掉。
    /// </para>
    /// </summary>
    public class IniCommentParseResult
    {
        /// <summary>註解是否為結構化格式。為 <c>false</c> 時其餘旗標一律為 <c>false</c>。</summary>
        public bool Structured { get; set; }

        /// <summary>是否寫了 <c>Type:</c>。為 <c>false</c> 時型別仍需由值推斷。</summary>
        public bool KindSpecified { get; set; }

        /// <summary>是否寫了 <c>Min:</c>。</summary>
        public bool MinSpecified { get; set; }

        /// <summary>是否寫了 <c>Max:</c>。</summary>
        public bool MaxSpecified { get; set; }
    }
}