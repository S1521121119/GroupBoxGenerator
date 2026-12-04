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
    /// 設定值的型別，對應結構化註解的 <c>; Type:</c>（不分大小寫）。
    /// </summary>
    public enum ConfigKind
    {
        /// <summary>任意文字，對應 <see cref="ConfigText"/>。</summary>
        Text,

        /// <summary>整數，對應 <see cref="ConfigInt"/>。</summary>
        Int,

        /// <summary>浮點數，對應 <see cref="ConfigDouble"/>。</summary>
        Double,

        /// <summary>布林，對應 <see cref="ConfigBool"/>。</summary>
        Bool,

        /// <summary>幾個固定字串擇一，對應 <see cref="ConfigEnum"/>。</summary>
        Enum
    }
}