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
//  2026-12-04      0.00.002        Jeff.WK.Lin             Add deep Clone, support using current value as default
//
//=============================================================================================================================

using System;
using System.Collections.Generic;
using System.Linq;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// <c>Type: Enum</c>：幾個固定字串擇一，候選清單寫在 <c>; Option: {a|b|c}</c>。
    /// <para>
    /// 值比對先區分大小寫、再忽略大小寫；忽略大小寫比對成功時，值會正規化成候選清單裡的寫法。
    /// </para>
    /// </summary>
    public class ConfigEnum : ConfigData<string>
    {
        /// <summary>
        /// 建立沒有候選值、值為空字串的列舉設定。
        /// </summary>
        public ConfigEnum()
        {
            Options = new List<ConfigOption>();
            Value = string.Empty;
        }

        /// <inheritdoc/>
        public override ConfigKind Kind
        {
            get { return ConfigKind.Enum; }
        }

        /// <summary>候選值清單，順序即輸出順序。</summary>
        public List<ConfigOption> Options { get; private set; }

        /// <summary>預設值，對應標了 <c>(*)</c> 的候選；<c>null</c> 表示沒有標。</summary>
        public string Default { get; set; }

        /// <summary>
        /// 找候選值：先區分大小寫，找不到再忽略大小寫。
        /// </summary>
        /// <returns>找到的候選；找不到時為 <c>null</c>。</returns>
        public ConfigOption FindOption(string value)
        {
            if (value == null) return null;
            return Options.FirstOrDefault(x => string.Equals(x.Value, value, StringComparison.Ordinal))
                ?? Options.FirstOrDefault(x => string.Equals(x.Value, value, StringComparison.OrdinalIgnoreCase));
        }

        /// <inheritdoc/>
        public override ConfigData Clone()
        {
            var clone = (ConfigEnum)base.Clone();
            clone.Options = Options.Select(x => new ConfigOption(x.Value, x.Description)).ToList();
            return clone;
        }

        /// <inheritdoc/>
        internal override void ApplyValueAsDefault()
        {
            if (Default == null && Options.Count > 0) Default = Value;
        }

        /// <inheritdoc/>
        public override IList<string> Validate()
        {
            var errors = base.Validate();
            if (Options.Count == 0) errors.Add(Prefix + "Enum has no options");

            var duplicates = Options.GroupBy(x => x.Value, StringComparer.Ordinal).Where(g => g.Count() > 1);
            foreach (var group in duplicates) errors.Add(Prefix + string.Format("duplicate option '{0}'", group.Key));

            if (Default != null && FindExact(Default) == null)
                errors.Add(Prefix + string.Format("default '{0}' is not one of the options", Default));

            if (IsValueValid && Options.Count > 0 && FindExact(Value) == null)
                errors.Add(Prefix + string.Format("value '{0}' is not one of the options", Value));

            return errors;
        }

        /// <inheritdoc/>
        protected override string Format(string value)
        {
            return value ?? string.Empty;
        }

        /// <inheritdoc/>
        protected override bool TryParse(string text, out string value)
        {
            var option = FindOption(text.Trim());
            value = option?.Value;
            return option != null;
        }

        /// <inheritdoc/>
        protected override void WriteTypeDetails(IList<string> lines)
        {
            if (Options.Count == 0) return;

            lines.Add(" Option: {" + string.Join("|", Options.Select(x => x.Value)) + "}");
            ConfigCommentCodec.EmitValueLines(Options.Select(x => x.Value).ToList(), value =>
            {
                var option = FindExact(value);
                return ConfigCommentCodec.WithDefaultMark(option.Description,
                    string.Equals(value, Default, StringComparison.Ordinal));
            }, lines);
        }

        /// <inheritdoc/>
        internal override void ReadTypeDetails(ConfigCommentBlocks blocks, IList<string> warnings)
        {
            if (!blocks.TryGet("Option", out string block))
            {
                warnings.Add("Enum has no Option block");
                return;
            }

            var values = new List<string>();
            var descriptions = new List<KeyValuePair<string, string>>();
            foreach (var line in ConfigCommentCodec.SplitLines(block))
            {
                if (ConfigCommentCodec.TryParseOptionList(line, values)) continue;

                if (ConfigCommentCodec.TryParseValueLine(line, out string value, out string description))
                    descriptions.Add(new KeyValuePair<string, string>(value, description));
                else
                    warnings.Add(string.Format("unexpected line in Option block: '{0}'", line));
            }

            if (values.Count == 0) warnings.Add("Option block has no {a|b|c} list");
            foreach (var value in values) Options.Add(new ConfigOption(value, string.Empty));

            foreach (var pair in descriptions)
            {
                var option = FindExact(pair.Key);
                if (option == null)
                {
                    warnings.Add(string.Format("description for unknown option '{0}'", pair.Key));
                    continue;
                }

                option.Description = ConfigCommentCodec.StripDefaultMark(pair.Value, out bool isDefault);
                if (!isDefault) continue;

                if (Default != null && Default != option.Value)
                    warnings.Add(string.Format("multiple defaults (*): '{0}' and '{1}'", Default, option.Value));
                Default = option.Value;
            }
        }

        /// <summary>區分大小寫找候選值。</summary>
        private ConfigOption FindExact(string value)
        {
            return Options.FirstOrDefault(x => string.Equals(x.Value, value, StringComparison.Ordinal));
        }
    }
}