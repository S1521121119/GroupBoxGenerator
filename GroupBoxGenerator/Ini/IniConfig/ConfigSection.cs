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
//  2026-12-04      0.00.002        Jeff.WK.Lin             Add deep Clone
//
//=============================================================================================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// 一個 ini Section：名稱、註解與底下的設定資料。
    /// </summary>
    public class ConfigSection
    {
        /// <summary>
        /// 建立空的 Section。
        /// </summary>
        /// <param name="name">Section 名稱。</param>
        public ConfigSection(string name)
        {
            Name = name ?? string.Empty;
            Comment = string.Empty;
            Items = new List<ConfigData>();
        }

        /// <summary>Section 名稱。</summary>
        public string Name { get; set; }

        /// <summary>Section 註解：寫在 <c>[Name]</c> 上方的普通文字，已去掉 <c>;</c>，多行以 CRLF 分隔。沒有結構。</summary>
        public string Comment { get; set; }

        /// <summary>底下的設定資料，順序同 ini 原始順序。</summary>
        public List<ConfigData> Items { get; private set; }

        /// <summary>
        /// 加入設定資料，並把它的 <see cref="ConfigData.Section"/> 設成這個 Section 的名稱。
        /// </summary>
        public void Add(ConfigData item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            item.Section = Name;
            Items.Add(item);
        }

        /// <summary>
        /// 深拷貝，含底下的設定資料。
        /// </summary>
        public ConfigSection Clone()
        {
            var clone = new ConfigSection(Name) { Comment = Comment };
            foreach (var item in Items) clone.Items.Add(item.Clone());
            return clone;
        }

        /// <summary>
        /// 依 key 名稱（區分大小寫）找設定資料。
        /// </summary>
        /// <returns>找到的設定資料；找不到時為 <c>null</c>。</returns>
        public ConfigData Find(string key)
        {
            return Items.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));
        }
    }
}