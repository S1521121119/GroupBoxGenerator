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
//  2026-12-04      0.00.002        Jeff.WK.Lin             Expose bound parsing and formatting
//
//=============================================================================================================================

using System.Collections.Generic;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// <c>Type: Double</c>：有限的浮點數，可選擇性帶 <c>Min</c>／<c>Max</c>。
    /// 數字一律以固定文化（小數點為 <c>.</c>、無千分位）讀寫。
    /// </summary>
    public class ConfigDouble : ConfigData<double>
    {
        /// <inheritdoc/>
        public override ConfigKind Kind
        {
            get { return ConfigKind.Double; }
        }

        /// <summary>下限，對應 <c>; Min:</c>。<c>null</c> 表示沒有下限（讀到 <c>-Inf</c> 也是），不寫出。</summary>
        public double? Min { get; set; }

        /// <summary>上限，對應 <c>; Max:</c>。<c>null</c> 表示沒有上限（讀到 <c>Inf</c> 也是），不寫出。</summary>
        public double? Max { get; set; }

        /// <inheritdoc/>
        public override IList<string> Validate()
        {
            var errors = base.Validate();
            if (Min.HasValue && Max.HasValue && Min.Value > Max.Value)
                errors.Add(Prefix + string.Format("Min {0} is greater than Max {1}", Format(Min.Value), Format(Max.Value)));

            if (IsValueValid && Min.HasValue && Value < Min.Value)
                errors.Add(Prefix + string.Format("value {0} is less than Min {1}", Format(Value), Format(Min.Value)));

            if (IsValueValid && Max.HasValue && Value > Max.Value)
                errors.Add(Prefix + string.Format("value {0} is greater than Max {1}", Format(Value), Format(Max.Value)));

            return errors;
        }

        /// <inheritdoc/>
        protected override string Format(double value)
        {
            return ConfigCommentCodec.FormatDouble(value);
        }

        /// <inheritdoc/>
        protected override bool TryParse(string text, out double value)
        {
            return ConfigCommentCodec.TryParseDouble(text, out value);
        }

        /// <inheritdoc/>
        protected override void WriteTypeDetails(IList<string> lines)
        {
            if (Min.HasValue) lines.Add(" Min: " + Format(Min.Value));
            if (Max.HasValue) lines.Add(" Max: " + Format(Max.Value));
        }

        /// <inheritdoc/>
        internal override void ReadTypeDetails(ConfigCommentBlocks blocks, IList<string> warnings)
        {
            Min = ReadBound(blocks, "Min", warnings);
            Max = ReadBound(blocks, "Max", warnings);
        }

        /// <summary>讀一個邊界；寫成 <c>Inf</c> 視同沒寫，不是數字時記警告並忽略。</summary>
        private static double? ReadBound(ConfigCommentBlocks blocks, string name, IList<string> warnings)
        {
            var text = blocks.FirstLine(name);
            if (text == null) return null;

            if (text.Length > 0 && TryParseBound(text, out double? bound)) return bound;

            warnings.Add(string.Format("{0} '{1}' is not a number, ignored", name, text));
            return null;
        }

        /// <summary>
        /// 解析邊界文字。空字串與 <c>Inf</c>／<c>-Inf</c> 等代表沒有限制，回傳 <c>true</c> 且 <paramref name="value"/> 為 <c>null</c>。
        /// </summary>
        /// <param name="text">邊界文字。</param>
        /// <param name="value">解析結果。</param>
        /// <returns>不是有限的數字時為 <c>false</c>。</returns>
        public static bool TryParseBound(string text, out double? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(text)) return true;
            return ConfigCommentCodec.TryParseBound(text, out value);
        }

        /// <summary>
        /// 把邊界格式化成文字；<c>null</c> 時依方向回傳 <c>-Inf</c> 或 <c>Inf</c>。
        /// </summary>
        /// <param name="value">邊界值。</param>
        /// <param name="isMax">是否為上限。</param>
        public static string FormatBound(double? value, bool isMax)
        {
            if (value.HasValue) return ConfigCommentCodec.FormatDouble(value.Value);
            return isMax ? "Inf" : "-Inf";
        }
    }
}