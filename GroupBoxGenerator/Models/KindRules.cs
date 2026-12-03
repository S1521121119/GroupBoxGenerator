using GroupBoxGenerator.Ini;
using System.Globalization;

namespace GroupBoxGenerator.Models
{
    /// <summary>
    /// 「哪個型別用得到哪些欄位」的單一權威來源。
    /// <para>
    /// 有三個消費者：Config 分頁的屬性表要決定哪幾列顯示、<see cref="IniCommentFormat"/>
    /// 要決定寫出哪幾個註解區塊、驗證要決定該不該檢查範圍。三處若各寫一份遲早會走鐘。
    /// </para>
    /// </summary>
    public static class KindRules
    {
        /// <summary>無界下限的顯示字樣（Double 專用）。</summary>
        public const string NegativeInfinityText = "-Inf";

        /// <summary>無界上限的顯示字樣（Double 專用）。</summary>
        public const string PositiveInfinityText = "Inf";

        /// <summary>小數位數上限。再多也不會有人看，且 NumericUpDown 會變得難用。</summary>
        public const int MaxDecimalPlaces = 6;

        /// <summary>該型別是否用得到候選值清單。</summary>
        public static bool UsesOptions(ValueKind kind)
        {
            return kind == ValueKind.Enum;
        }

        /// <summary>該型別是否用得到 Min / Max。</summary>
        public static bool UsesRange(ValueKind kind)
        {
            return kind == ValueKind.Int || kind == ValueKind.Double;
        }

        /// <summary>該型別是否用小數（決定要不要輸出 DecimalPlaces / Increment）。</summary>
        public static bool UsesDecimals(ValueKind kind)
        {
            return kind == ValueKind.Double;
        }

        /// <summary>
        /// 該型別「無下限」的慣例值。Int 用 <see cref="int.MinValue"/>，Double 用負無限大。
        /// </summary>
        public static double DefaultMin(ValueKind kind)
        {
            return kind == ValueKind.Double ? double.NegativeInfinity : int.MinValue;
        }

        /// <summary>該型別「無上限」的慣例值。規則同 <see cref="DefaultMin"/>。</summary>
        public static double DefaultMax(ValueKind kind)
        {
            return kind == ValueKind.Double ? double.PositiveInfinity : int.MaxValue;
        }

        /// <summary>判斷下限是否等於慣例值。等於就代表沒有實質下限，ToPlain 不必寫出來。</summary>
        public static bool IsDefaultMin(ValueKind kind, double value)
        {
            return value <= DefaultMin(kind);
        }

        /// <summary>判斷上限是否等於慣例值。</summary>
        public static bool IsDefaultMax(ValueKind kind, double value)
        {
            return value >= DefaultMax(kind);
        }

        /// <summary>
        /// 把邊界值格式化成人看得懂的字樣。無限大寫成 <c>-Inf</c> / <c>Inf</c>，
        /// 其餘用不帶千分位的固定文化格式（避免不同地區的小數點差異）。
        /// </summary>
        public static string FormatBound(double value)
        {
            if (double.IsNegativeInfinity(value)) return NegativeInfinityText;
            if (double.IsPositiveInfinity(value)) return PositiveInfinityText;
            return value.ToString("0.###############", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 解析邊界值，同時接受 <see cref="FormatBound"/> 產出的無限大字樣。
        /// </summary>
        public static bool TryParseBound(string text, out double value)
        {
            value = 0;
            if (string.IsNullOrEmpty(text)) return false;

            var trimmed = text.Trim();
            if (trimmed == NegativeInfinityText || trimmed == "-Infinity")
            {
                value = double.NegativeInfinity;
                return true;
            }
            if (trimmed == PositiveInfinityText || trimmed == "+Inf" || trimmed == "Infinity")
            {
                value = double.PositiveInfinity;
                return true;
            }

            return double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>
        /// 由數值字面值推小數位數，例 <c>3.14</c> → <c>2</c>。
        /// 沒有小數點時回傳 1（NumericUpDown 若給 0 位就等於退化成整數框）。
        /// </summary>
        public static int DecimalPlacesOf(string content)
        {
            if (string.IsNullOrEmpty(content)) return 1;

            var text = content.Trim();
            var dot = text.IndexOf('.');
            if (dot < 0) return 1;

            var digits = 0;
            for (var i = dot + 1; i < text.Length; i++)
            {
                if (!char.IsDigit(text[i])) break;
                digits++;
            }

            if (digits < 1) return 1;
            return digits > MaxDecimalPlaces ? MaxDecimalPlaces : digits;
        }
    }
}