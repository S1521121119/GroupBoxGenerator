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
//
//=============================================================================================================================

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// <see cref="ConfigEnum"/> 的一個候選值與它的說明。
    /// </summary>
    public class ConfigOption
    {
        /// <summary>
        /// 建立候選值。
        /// </summary>
        /// <param name="value">候選值，寫在 <c>{a|b|c}</c> 裡的字串。</param>
        /// <param name="description">說明文字，不含 <c>(*)</c>。</param>
        public ConfigOption(string value, string description)
        {
            Value = value ?? string.Empty;
            Description = description ?? string.Empty;
        }

        /// <summary>候選值。</summary>
        public string Value { get; set; }

        /// <summary>說明文字，不含 <c>(*)</c>；預設值由 <see cref="ConfigEnum.Default"/> 決定。</summary>
        public string Description { get; set; }

        /// <summary>除錯用：<c>Value : Description</c>。</summary>
        public override string ToString()
        {
            return Value + " : " + Description;
        }
    }
}