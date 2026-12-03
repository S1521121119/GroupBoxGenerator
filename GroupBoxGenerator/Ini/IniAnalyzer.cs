using GroupBoxGenerator.Models;
using GroupBoxGenerator.Scripting;
using IniParser.Model;
using IniParser.Parser;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace GroupBoxGenerator.Ini
{
    /// <summary>
    /// 把 ini 文字解析成 <see cref="SectionModel"/>。<see cref="Parse"/> 只取第一個 Section，<see cref="ParseAll"/> 取全部。
    /// </summary>
    public static class IniAnalyzer
    {
        /// <summary>
        /// 抓 Key 註解裡的 <c>{a|b|c}</c> 候選片段。容忍大括號內外的空白與其他文字。
        /// </summary>
        private static readonly Regex _enumPattern = new Regex(@"\{([^{}]*\|[^{}]*)\}", RegexOptions.Compiled);

        /// <summary>
        /// 被視為布林的字面值。
        /// <para>
        /// 刻意不含 <c>0</c> / <c>1</c>：推斷順序是 Bool 先於 Int，若把 0/1 算進來，
        /// 像 <c>hostCallLogLevel=0</c> 這種等級值就永遠推不出 Int，Min/Max 也就沒有用武之地。
        /// 真的要 Bool 的話在屬性表手動改 Type 即可。
        /// </para>
        /// </summary>
        private static readonly string[] _boolLiterals = { "true", "false", "yes", "no" };

        /// <summary>
        /// 解析 ini 文字。解析錯誤與被忽略的 Section 都寫進 <paramref name="warnings"/>，不擲例外。
        /// </summary>
        /// <param name="iniText">ini 原始文字。</param>
        /// <param name="warnings">回傳過程中產生的警告訊息，呼叫端負責寫 Log。</param>
        /// <returns>第一個 Section 的分析結果；沒有任何 Section 時回傳 <c>null</c>。</returns>
        public static SectionModel Parse(string iniText, out IList<string> warnings)
        {
            warnings = new List<string>();

            var data = ParseData(iniText, warnings);
            if (data == null) return null;

            var sections = data.Sections.ToList();
            for (var i = 1; i < sections.Count; i++)
            {
                warnings.Add("WARN ignored section: " + sections[i].SectionName);
            }

            return BuildSection(sections[0], warnings);
        }

        /// <summary>
        /// 解析 ini 文字的所有 Section。解析錯誤寫進 <paramref name="warnings"/>，不擲例外。
        /// </summary>
        /// <param name="iniText">ini 原始文字。</param>
        /// <param name="warnings">回傳過程中產生的警告訊息，呼叫端負責寫 Log。</param>
        /// <returns>依 ini 順序的分析結果；沒有任何 Section 時回傳空清單。</returns>
        public static IList<SectionModel> ParseAll(string iniText, out IList<string> warnings)
        {
            warnings = new List<string>();

            var result = new List<SectionModel>();
            var data = ParseData(iniText, warnings);
            if (data == null) return result;

            foreach (var section in data.Sections) result.Add(BuildSection(section, warnings));
            return result;
        }

        /// <summary>
        /// 跑 ini parser。解析失敗或沒有任何 Section 時寫警告並回傳 <c>null</c>。
        /// </summary>
        private static IniData ParseData(string iniText, IList<string> warnings)
        {
            var parser = new IniDataParser();
            parser.Configuration.ThrowExceptionsOnError = false;
            parser.Configuration.SkipInvalidLines = true;

            IniData data;
            try
            {
                data = parser.Parse(iniText ?? string.Empty);
            }
            catch (Exception ex)
            {
                warnings.Add("ERROR ini parse failed: " + ex.Message);
                return null;
            }

            if (parser.HasError)
            {
                foreach (var error in parser.Errors)
                {
                    warnings.Add("WARN ini parse: " + error.Message);
                }
            }

            if (data == null || data.Sections.Count == 0)
            {
                warnings.Add("ERROR no section found");
                return null;
            }

            return data;
        }

        /// <summary>
        /// 把單一 <see cref="SectionData"/> 轉成 <see cref="SectionModel"/>。
        /// </summary>
        private static SectionModel BuildSection(SectionData section, IList<string> warnings)
        {
            var model = new SectionModel
            {
                Name = section.SectionName,
                Comment = CleanComments(section.Comments)
            };

            foreach (var key in section.Keys)
            {
                model.Keys.Add(BuildKey(key));
            }

            warnings.Add(string.Format("Section: {0} ({1} keys)", model.Name, model.Keys.Count));
            return model;
        }

        /// <summary>
        /// 把單一 <see cref="KeyData"/> 轉成 <see cref="KeyModel"/>。
        /// <para>
        /// 先試結構化註解（<see cref="IniCommentFormat"/>），認不出來才退回舊路：
        /// 整段註解當說明、<c>{a|b|c}</c> 抓候選、其餘靠值推斷。
        /// </para>
        /// </summary>
        private static KeyModel BuildKey(KeyData key)
        {
            var model = new KeyModel
            {
                KeyName = key.KeyName,
                RawValue = key.Value ?? string.Empty
            };
            model.Content = model.RawValue;

            var parsed = IniCommentFormat.Parse(key.Comments, model);
            if (!parsed.Structured)
            {
                var comment = CleanComments(key.Comments);
                var options = ExtractOptions(ref comment);
                model.Description = comment;
                if (options.Count > 0) model.Options = options;
            }

            if (!parsed.KindSpecified) model.Kind = InferKind(model);
            if (!parsed.MinSpecified) model.Min = KindRules.DefaultMin(model.Kind);
            if (!parsed.MaxSpecified) model.Max = KindRules.DefaultMax(model.Kind);

            // ini 當下的值就是預設值，標在對應選項的說明前面。
            IniCommentFormat.MarkDefault(model);

            if (string.IsNullOrEmpty(model.Name)) model.Name = NamingHelper.ToDisplayText(model.KeyName);

            return model;
        }

        /// <summary>
        /// 由候選清單與值推斷型別，順序為 Enum → Bool → Int → Double → Text。
        /// <para>
        /// Double 排在 Int 之後：<c>3</c> 兩者都認得，先到先贏才不會把整數欄位變成帶小數的框。
        /// </para>
        /// </summary>
        private static ValueKind InferKind(KeyModel model)
        {
            if (model.Options != null && model.Options.Count > 0) return ValueKind.Enum;
            if (IsBool(model.RawValue)) return ValueKind.Bool;
            if (int.TryParse(model.RawValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                return ValueKind.Int;

            if (double.TryParse(model.RawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out double real)
                && !double.IsNaN(real) && !double.IsInfinity(real))
                return ValueKind.Double;

            return ValueKind.Text;
        }

        /// <summary>
        /// 從註解中抽出 <c>{a|b|c}</c> 候選值，並就地把該片段從註解移除。
        /// </summary>
        /// <param name="comment">註解內容，會被改寫成移除候選片段後的版本。</param>
        /// <returns>候選值清單；沒有候選片段時回傳空清單。</returns>
        private static IList<string> ExtractOptions(ref string comment)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(comment)) return result;

            var match = _enumPattern.Match(comment);
            if (!match.Success) return result;

            foreach (var raw in match.Groups[1].Value.Split('|'))
            {
                var candidate = raw.Trim();
                if (candidate.Length > 0 && !result.Contains(candidate))
                {
                    result.Add(candidate);
                }
            }

            comment = CollapseSpaces(comment.Remove(match.Index, match.Length));
            return result;
        }

        /// <summary>
        /// 判斷字串是否為可辨識的布林字面值。
        /// </summary>
        private static bool IsBool(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            var text = value.Trim();
            return _boolLiterals.Any(x => string.Equals(x, text, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 清理註解：去掉 <c>;</c> 前綴與前後空白，多行以 CRLF 併接。
        /// </summary>
        private static string CleanComments(IEnumerable<string> comments)
        {
            if (comments == null) return string.Empty;

            var builder = new StringBuilder();
            foreach (var line in comments)
            {
                if (line == null) continue;
                var text = line.TrimStart().TrimStart(';').Trim();
                if (text.Length == 0) continue;

                if (builder.Length > 0) builder.Append("\r\n");
                builder.Append(text);
            }
            return builder.ToString();
        }

        /// <summary>
        /// 把連續空白壓成單一空白，並去掉前後空白。移除候選片段後會留下多餘空格，需要這道。
        /// </summary>
        private static string CollapseSpaces(string text)
        {
            return Regex.Replace(text ?? string.Empty, @"[ \t]{2,}", " ").Trim();
        }
    }
}