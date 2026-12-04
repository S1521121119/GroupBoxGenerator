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
//  2026-12-04      0.00.002        Jeff.WK.Lin             Support using current value as default
//  2026-12-04      0.00.003        Jeff.WK.Lin             Describe values under Option: {true|false}
//
//=============================================================================================================================

using System;
using System.Collections.Generic;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// <c>Type: Bool</c>：布林值。
    /// <para>
    /// 值讀取時接受 <c>true</c>／<c>false</c>（不分大小寫）與 <c>1</c>／<c>0</c>，寫出一律為 <c>true</c>／<c>false</c>，
    /// 與 <c>IniFile</c> 的行為一致。
    /// </para>
    /// <para>
    /// 兩個值的說明寫在 <c>; Option: {true|false}</c> 之下（<c>true</c> 在前），預設值以 <c>(*)</c> 標在說明前面。
    /// </para>
    /// </summary>
    public class ConfigBool : ConfigData<bool>
    {
        /// <summary>
        /// 建立說明皆為空字串、沒有預設值的布林設定。
        /// </summary>
        public ConfigBool()
        {
            FalseDescription = string.Empty;
            TrueDescription = string.Empty;
        }

        /// <inheritdoc/>
        public override ConfigKind Kind
        {
            get { return ConfigKind.Bool; }
        }

        /// <summary><c>false</c> 代表的行為說明（不含 <c>(*)</c>）。</summary>
        public string FalseDescription { get; set; }

        /// <summary><c>true</c> 代表的行為說明（不含 <c>(*)</c>）。</summary>
        public string TrueDescription { get; set; }

        /// <summary>預設值，對應標了 <c>(*)</c> 的那一行；<c>null</c> 表示沒有標。</summary>
        public bool? Default { get; set; }

        /// <inheritdoc/>
        internal override void ApplyValueAsDefault()
        {
            if (!Default.HasValue) Default = Value;
        }

        /// <inheritdoc/>
        protected override string Format(bool value)
        {
            return value ? "true" : "false";
        }

        /// <inheritdoc/>
        protected override bool TryParse(string text, out bool value)
        {
            var trimmed = text.Trim();
            if (bool.TryParse(trimmed, out value)) return true;

            if (trimmed == "1")
            {
                value = true;
                return true;
            }
            if (trimmed == "0")
            {
                value = false;
                return true;
            }

            value = false;
            return false;
        }

        /// <inheritdoc/>
        protected override void WriteTypeDetails(IList<string> lines)
        {
            ConfigCommentCodec.EmitOptionBlock(ConfigCommentCodec.BoolValues, value =>
            {
                var flag = value == "true";
                var description = flag ? TrueDescription : FalseDescription;
                return ConfigCommentCodec.WithDefaultMark(description, Default.HasValue && Default.Value == flag);
            }, lines);
        }

        /// <inheritdoc/>
        internal override void ReadTypeDetails(ConfigCommentBlocks blocks, IList<string> warnings)
        {
            if (!blocks.TryGet("Option", out string block)) return;

            var values = new List<string>();
            var descriptions = new List<KeyValuePair<string, string>>();
            ConfigCommentCodec.ReadOptionBlock(block, values, descriptions, warnings);

            if (values.Count > 0 && !new HashSet<string>(values, StringComparer.OrdinalIgnoreCase)
                    .SetEquals(ConfigCommentCodec.BoolValues))
                warnings.Add("Bool Option list must be {true|false}");

            foreach (var pair in descriptions)
            {
                var value = pair.Key.ToLowerInvariant();
                if (Array.IndexOf(ConfigCommentCodec.BoolValues, value) < 0)
                {
                    warnings.Add(string.Format("description for unknown option '{0}'", pair.Key));
                    continue;
                }

                var flag = value == "true";
                var description = ConfigCommentCodec.StripDefaultMark(pair.Value, out bool isDefault);

                if (flag) TrueDescription = description;
                else FalseDescription = description;

                if (!isDefault) continue;
                if (Default.HasValue && Default.Value != flag)
                    warnings.Add("both 'true' and 'false' are marked as default (*)");
                Default = flag;
            }
        }
    }
}