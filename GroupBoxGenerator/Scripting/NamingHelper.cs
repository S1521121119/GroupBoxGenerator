using AggregateUtilityCore.UtilityFiles.IniConfig;
using GroupBoxGenerator.Output;
using System;
using System.Text;
using System.Text.RegularExpressions;

namespace GroupBoxGenerator.Scripting
{
    /// <summary>
    /// 識別字與顯示文字的推導。
    /// <para>
    /// <b>只有 <see cref="ScriptBuilder"/> 與 <see cref="ScriptValidator"/> 可以使用本類別。</b>
    /// <see cref="CodeGenerator"/> 與 <see cref="CustomGroupBoxRenderer"/> 一律讀 Script 裡已推導好的字面值，
    /// 不得呼叫這裡的任何方法，否則 Script 就不再自足。
    /// </para>
    /// </summary>
    public static class NamingHelper
    {
        /// <summary>C# 識別字的合法形式（不檢查保留字）。</summary>
        private static readonly Regex _identifierPattern = new Regex(@"^[A-Za-z_][A-Za-z0-9_]*$", RegexOptions.Compiled);

        /// <summary>切詞用：非英數字元皆視為分隔。</summary>
        private static readonly Regex _nonWordPattern = new Regex(@"[^A-Za-z0-9]+", RegexOptions.Compiled);

        /// <summary>
        /// 轉成 PascalCase。<c>lastMacAddress</c> → <c>LastMacAddress</c>。
        /// </summary>
        public static string ToPascalCase(string text)
        {
            var builder = new StringBuilder();
            foreach (var word in SplitWords(text))
            {
                builder.Append(char.ToUpperInvariant(word[0]));
                if (word.Length > 1) builder.Append(word.Substring(1));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 轉成 UPPER_SNAKE。<c>lastMacAddress</c> → <c>LAST_MAC_ADDRESS</c>。
        /// </summary>
        public static string ToUpperSnakeCase(string text)
        {
            return string.Join("_", SplitWords(text)).ToUpperInvariant();
        }

        /// <summary>
        /// 轉成顯示文字。<c>lastMacAddress</c> → <c>Last Mac Address</c>。
        /// </summary>
        public static string ToDisplayText(string text)
        {
            var builder = new StringBuilder();
            foreach (var word in SplitWords(text))
            {
                if (builder.Length > 0) builder.Append(' ');
                builder.Append(char.ToUpperInvariant(word[0]));
                if (word.Length > 1) builder.Append(word.Substring(1));
            }
            return builder.ToString();
        }

        /// <summary>
        /// 組控制項欄位名。<c>("txt", "lastMacAddress")</c> → <c>txtLastMacAddress</c>。
        /// </summary>
        public static string ToControlName(string prefix, string key)
        {
            return prefix + ToPascalCase(key);
        }

        /// <summary>
        /// 清成合法的 C# 識別字：去掉非法字元，開頭是數字時補底線。
        /// </summary>
        public static string ToSafeIdentifier(string text)
        {
            var pascal = ToPascalCase(text);
            if (pascal.Length == 0) return "_";
            if (char.IsDigit(pascal[0])) return "_" + pascal;
            return pascal;
        }

        /// <summary>
        /// 檢查是否為合法的 C# 識別字。供 <see cref="ScriptValidator"/> 驗證手改過的 Script。
        /// </summary>
        public static bool IsValidIdentifier(string text)
        {
            return !string.IsNullOrEmpty(text) && _identifierPattern.IsMatch(text);
        }

        /// <summary>
        /// 取型別對應的控制項名稱前綴。
        /// </summary>
        public static string PrefixOf(ConfigKind kind)
        {
            switch (kind)
            {
                case ConfigKind.Int: return "nud";
                case ConfigKind.Double: return "nud";
                case ConfigKind.Bool: return "chk";
                case ConfigKind.Enum: return "cmb";
                default: return "txt";
            }
        }

        /// <summary>
        /// 切詞：先以非英數字元分段，再在 camelCase 的大小寫交界處斷開。
        /// </summary>
        private static string[] SplitWords(string text)
        {
            if (string.IsNullOrEmpty(text)) return new string[0];

            var spaced = _nonWordPattern.Replace(text, " ");
            spaced = Regex.Replace(spaced, @"(?<=[a-z0-9])(?=[A-Z])", " ");
            spaced = Regex.Replace(spaced, @"(?<=[A-Za-z])(?=[0-9])", " ");
            return spaced.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }
    }
}