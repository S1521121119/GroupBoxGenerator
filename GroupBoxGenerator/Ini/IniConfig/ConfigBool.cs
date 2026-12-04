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
    /// 不寫 <c>Option</c>；兩個值的說明寫在 <c>Type: Bool</c> 之後（<c>false</c> 在前），預設值以 <c>(*)</c> 標在說明前面。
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
            ConfigCommentCodec.EmitValueLines(ConfigCommentCodec.BoolValues, value =>
            {
                var flag = value == "true";
                var description = flag ? TrueDescription : FalseDescription;
                return ConfigCommentCodec.WithDefaultMark(description, Default.HasValue && Default.Value == flag);
            }, lines);
        }

        /// <inheritdoc/>
        internal override void ReadTypeDetails(ConfigCommentBlocks blocks, IList<string> warnings)
        {
            if (!blocks.TryGet("Type", out string typeBlock)) return;

            var lines = ConfigCommentCodec.SplitLines(typeBlock);
            for (var i = 1; i < lines.Count; i++)
            {
                if (!ConfigCommentCodec.TryParseValueLine(lines[i], out string value, out string description)
                    || Array.IndexOf(ConfigCommentCodec.BoolValues, value.ToLowerInvariant()) < 0)
                {
                    warnings.Add(string.Format("unexpected line in Bool Type block: '{0}'", lines[i]));
                    continue;
                }

                var flag = value.ToLowerInvariant() == "true";
                description = ConfigCommentCodec.StripDefaultMark(description, out bool isDefault);

                if (flag) TrueDescription = description;
                else FalseDescription = description;

                if (!isDefault) continue;
                if (Default.HasValue && Default.Value != flag)
                    warnings.Add("both 'false' and 'true' are marked as default (*)");
                Default = flag;
            }
        }
    }
}