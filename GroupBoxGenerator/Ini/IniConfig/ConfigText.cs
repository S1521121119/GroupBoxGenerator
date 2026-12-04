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
    /// <c>Type: Text</c>：任意文字，任何字串都合法。
    /// </summary>
    public class ConfigText : ConfigData<string>
    {
        /// <summary>
        /// 建立值為空字串的文字設定。
        /// </summary>
        public ConfigText()
        {
            Value = string.Empty;
        }

        /// <inheritdoc/>
        public override ConfigKind Kind
        {
            get { return ConfigKind.Text; }
        }

        /// <inheritdoc/>
        protected override string Format(string value)
        {
            return value ?? string.Empty;
        }

        /// <inheritdoc/>
        protected override bool TryParse(string text, out string value)
        {
            value = text;
            return true;
        }
    }
}