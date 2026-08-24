using System.Collections.Generic;

namespace GroupBoxGenerator
{
    /// <summary>
    /// 值的型別種類。推斷順序為 Enum → Bool → Int → Text。
    /// </summary>
    public enum ValueKind
    {
        /// <summary>文字，對應 TextBox。</summary>
        Text,

        /// <summary>整數，對應 NumericUpDown。</summary>
        Int,

        /// <summary>布林，對應 CheckBox。</summary>
        Bool,

        /// <summary>列舉，對應 ComboBox。</summary>
        Enum
    }

    /// <summary>
    /// 單一 ini Key 的分析結果。純資料，無 UI 相依。
    /// </summary>
    public class KeyModel
    {
        /// <summary>ini 原始 key 名稱。</summary>
        public string KeyName { get; set; }

        /// <summary>推斷出的值型別。</summary>
        public ValueKind Kind { get; set; }

        /// <summary>ini 原始值，保留供除錯與重設使用。</summary>
        public string RawValue { get; set; }

        /// <summary>目前值。一律以字串保存，語意依 <see cref="Kind"/> 解讀。</summary>
        public string Content { get; set; }

        /// <summary>Enum 候選值清單。非 Enum 時為空集合。</summary>
        public IList<string> Options { get; set; }

        /// <summary>Int 下限。非 Int 時無意義。</summary>
        public int Min { get; set; }

        /// <summary>Int 上限。非 Int 時無意義。</summary>
        public int Max { get; set; }

        /// <summary>已清理過的 Key 註解（去除 <c>;</c> 前綴與 <c>{a|b|c}</c> 片段）。</summary>
        public string Comment { get; set; }

        /// <summary>
        /// 建立一個預設值為 Text 型別、int 全範圍的 <see cref="KeyModel"/>。
        /// </summary>
        public KeyModel()
        {
            Kind = ValueKind.Text;
            Options = new List<string>();
            Min = int.MinValue;
            Max = int.MaxValue;
            RawValue = string.Empty;
            Content = string.Empty;
            Comment = string.Empty;
        }
    }

    /// <summary>
    /// 單一 ini Section 的分析結果。純資料，無 UI 相依。
    /// </summary>
    public class SectionModel
    {
        /// <summary>Section 名稱。</summary>
        public string Name { get; set; }

        /// <summary>已清理過的 Section 註解。</summary>
        public string Comment { get; set; }

        /// <summary>Section 底下的 Key 清單，順序同 ini 原始順序。</summary>
        public IList<KeyModel> Keys { get; set; }

        /// <summary>
        /// 建立一個空的 <see cref="SectionModel"/>。
        /// </summary>
        public SectionModel()
        {
            Name = string.Empty;
            Comment = string.Empty;
            Keys = new List<KeyModel>();
        }
    }
}
