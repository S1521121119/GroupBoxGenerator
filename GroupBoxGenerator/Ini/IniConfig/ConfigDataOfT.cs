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
    /// 具備型別化 <see cref="Value"/> 的設定資料。值字串與 <typeparamref name="T"/> 的雙向轉換集中在這一層。
    /// </summary>
    /// <typeparam name="T">值的 CLR 型別。</typeparam>
    public abstract class ConfigData<T> : ConfigData
    {
        private T _value;

        /// <summary>解析失敗時保留的原字串；為 <c>null</c> 表示值合法。</summary>
        private string _invalidText;

        /// <summary>型別化的值。設定後 <see cref="IsValueValid"/> 恢復為 <c>true</c>。</summary>
        public T Value
        {
            get { return _value; }
            set
            {
                _value = value;
                _invalidText = null;
            }
        }

        /// <inheritdoc/>
        public override string ValueText
        {
            get { return _invalidText ?? Format(_value); }
        }

        /// <inheritdoc/>
        public override bool IsValueValid
        {
            get { return _invalidText == null; }
        }

        /// <inheritdoc/>
        public override bool SetValueText(string text)
        {
            if (TryParse(text ?? string.Empty, out T parsed))
            {
                Value = parsed;
                return true;
            }

            _invalidText = text ?? string.Empty;
            return false;
        }

        /// <summary>把值格式化成 ini 的值字串。</summary>
        protected abstract string Format(T value);

        /// <summary>把 ini 的值字串解析成值。</summary>
        /// <param name="text">值字串，不為 <c>null</c>。</param>
        /// <param name="value">解析結果。</param>
        /// <returns>解析成功時為 <c>true</c>。</returns>
        protected abstract bool TryParse(string text, out T value);
    }
}