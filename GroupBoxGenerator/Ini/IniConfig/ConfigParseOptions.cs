//=============================================================================================================================
//
//                                                  EDIT HISTORY FOR MODULE
//
//  This section contains comments describing changes made to the module.
//  Notice that changes are listed in chronological order.
//
//  when            ver             who                     what, where, why
//  ----------      ----------      ----------------        -------------------------------------------------------------------
//  2026-12-04      0.00.001        Jeff.WK.Lin             Create
//
//=============================================================================================================================

using System;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// 解析 ini 時的選用行為。不傳（<c>null</c>）或保持預設值時，完全依 <c>docs/IniComment.md</c> 的規格解析。
    /// </summary>
    public class ConfigParseOptions
    {
        /// <summary>
        /// 註解沒寫 <c>Name</c> 時，以 key 名稱推導顯示名稱；<c>null</c> 時顯示名稱就是 key 名稱。
        /// </summary>
        public Func<string, string> DefaultName { get; set; }

        /// <summary>
        /// Enum／Bool 沒有任何一項標 <c>(*)</c> 時，把目前合法的值當成預設值。
        /// </summary>
        public bool UseValueAsDefault { get; set; }
    }
}