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

using System;
using System.Collections.Generic;
using System.Globalization;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// <c>Type: Int</c>：32 位元整數，可選擇性帶 <c>Min</c>／<c>Max</c>。
    /// </summary>
    public class ConfigInt : ConfigData<int>
    {
        /// <inheritdoc/>
        public override ConfigKind Kind
        {
            get { return ConfigKind.Int; }
        }

        /// <summary>下限，對應 <c>; Min:</c>。<c>null</c> 表示沒有下限，不寫出。</summary>
        public int? Min { get; set; }

        /// <summary>上限，對應 <c>; Max:</c>。<c>null</c> 表示沒有上限，不寫出。</summary>
        public int? Max { get; set; }

        /// <inheritdoc/>
        public override IList<string> Validate()
        {
            var errors = base.Validate();
            if (Min.HasValue && Max.HasValue && Min.Value > Max.Value)
                errors.Add(Prefix + string.Format("Min {0} is greater than Max {1}", Min.Value, Max.Value));

            if (IsValueValid && Min.HasValue && Value < Min.Value)
                errors.Add(Prefix + string.Format("value {0} is less than Min {1}", Value, Min.Value));

            if (IsValueValid && Max.HasValue && Value > Max.Value)
                errors.Add(Prefix + string.Format("value {0} is greater than Max {1}", Value, Max.Value));

            return errors;
        }

        /// <inheritdoc/>
        protected override string Format(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <inheritdoc/>
        protected override bool TryParse(string text, out int value)
        {
            return int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);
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

        /// <summary>讀一個邊界；寫成 <c>Inf</c> 視同沒寫，非整數或超出 int 範圍時記警告並忽略。</summary>
        private static int? ReadBound(ConfigCommentBlocks blocks, string name, IList<string> warnings)
        {
            var text = blocks.FirstLine(name);
            if (text == null) return null;

            if (!ConfigCommentCodec.TryParseBound(text, out double? _))
            {
                warnings.Add(string.Format("{0} '{1}' is not a number, ignored", name, text));
                return null;
            }
            if (!TryParseBound(text, out int? bound))
            {
                warnings.Add(string.Format("{0} '{1}' is not a valid Int bound, ignored", name, text));
                return null;
            }
            return bound;
        }

        /// <summary>
        /// 解析邊界文字。空字串與 <c>Inf</c>／<c>-Inf</c> 等代表沒有限制，回傳 <c>true</c> 且 <paramref name="value"/> 為 <c>null</c>。
        /// </summary>
        /// <param name="text">邊界文字。</param>
        /// <param name="value">解析結果。</param>
        /// <returns>不是數字、不是整數或超出 int 範圍時為 <c>false</c>。</returns>
        public static bool TryParseBound(string text, out int? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(text)) return true;
            if (!ConfigCommentCodec.TryParseBound(text, out double? bound)) return false;
            if (!bound.HasValue) return true;

            var number = bound.Value;
            if (number != Math.Floor(number) || number < int.MinValue || number > int.MaxValue) return false;

            value = (int)number;
            return true;
        }

        /// <summary>
        /// 把邊界格式化成文字；<c>null</c> 時依方向回傳 <c>-Inf</c> 或 <c>Inf</c>。
        /// </summary>
        /// <param name="value">邊界值。</param>
        /// <param name="isMax">是否為上限。</param>
        public static string FormatBound(int? value, bool isMax)
        {
            if (value.HasValue) return value.Value.ToString(CultureInfo.InvariantCulture);
            return isMax ? "Inf" : "-Inf";
        }
    }
}