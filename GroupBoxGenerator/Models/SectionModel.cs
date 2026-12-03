using System.Collections.Generic;

namespace GroupBoxGenerator.Models
{
    /// <summary>
    /// 值的型別種類。推斷順序為 Enum → Bool → Int → Double → Text。
    /// </summary>
    public enum ValueKind
    {
        /// <summary>文字，對應 TextBox。</summary>
        Text,

        /// <summary>整數，對應 NumericUpDown。</summary>
        Int,

        /// <summary>浮點數，對應 NumericUpDown（帶小數位）。</summary>
        Double,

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

        /// <summary>
        /// 顯示名稱，對應註解結構的 <c>; Name:</c>，產 Script 時成為 <c>LabelText</c>。
        /// 空字串時由 <c>ScriptBuilder</c> 退回 KeyName 拆詞的結果。
        /// </summary>
        public string Name { get; set; }

        /// <summary>推斷出的值型別。</summary>
        public ValueKind Kind { get; set; }

        /// <summary>ini 原始值，保留供除錯與重設使用。</summary>
        public string RawValue { get; set; }

        /// <summary>目前值。一律以字串保存，語意依 <see cref="Kind"/> 解讀。</summary>
        public string Content { get; set; }

        /// <summary>Enum 候選值清單。非 Enum 時為空集合。</summary>
        public IList<string> Options { get; set; }

        /// <summary>
        /// 各候選值的說明文字，對應註解結構 <c>; Option:</c> 底下的子項；
        /// Bool 則對應 <c>; Type: Bool</c> 底下的 <c>false</c>／<c>true</c> 說明行（鍵為小寫）。
        /// <para>
        /// 只服務 ToPlain 的原樣寫回：<b>不進 Script、不影響產碼</b>。
        /// </para>
        /// </summary>
        public IDictionary<string, string> OptionDescriptions { get; set; }

        /// <summary>
        /// 下限。非數值型別時無意義。無界時為 <see cref="double.NegativeInfinity"/>
        /// （Int 的無界慣例值是 <see cref="int.MinValue"/>，見 <see cref="KindRules"/>）。
        /// </summary>
        public double Min { get; set; }

        /// <summary>上限。規則同 <see cref="Min"/>。</summary>
        public double Max { get; set; }

        /// <summary>
        /// 說明文字，對應註解結構的 <c>; Description:</c>。
        /// 非結構化的註解會整段落在這裡（已去除 <c>;</c> 前綴與 <c>{a|b|c}</c> 片段）。
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 是否畫出這一列（Label 與輸入控制項），對應註解結構的 <c>; Visible:</c>。
        /// <para>
        /// 只影響畫面：為 <c>false</c> 時 Preview 不畫、排版不佔位，產出的 Designer 設 <c>Visible = false</c>；
        /// POCO 屬性與 Set/Get 方法照樣產生。
        /// </para>
        /// </summary>
        public bool Visible { get; set; }

        /// <summary>
        /// 是否唯讀（使用者看得到但改不了），對應註解結構的 <c>; ReadOnly:</c>。
        /// <para>
        /// 只影響畫面：為 <c>true</c> 時輸入控制項設 <c>Enabled = false</c>（Label 不動，tooltip 才看得到）；
        /// POCO 屬性與 Set/Get 方法照樣產生。
        /// </para>
        /// </summary>
        public bool ReadOnly { get; set; }

        /// <summary>
        /// 建立一個預設值為 Text 型別、int 全範圍、可見且可修改的 <see cref="KeyModel"/>。
        /// </summary>
        public KeyModel()
        {
            Kind = ValueKind.Text;
            Options = new List<string>();
            OptionDescriptions = new Dictionary<string, string>();
            Min = int.MinValue;
            Max = int.MaxValue;
            KeyName = string.Empty;
            Name = string.Empty;
            RawValue = string.Empty;
            Content = string.Empty;
            Description = string.Empty;
            Visible = true;
            ReadOnly = false;
        }

        /// <summary>
        /// 深拷貝。
        /// </summary>
        public KeyModel Clone()
        {
            var clone = (KeyModel)MemberwiseClone();
            clone.Options = new List<string>(Options);
            clone.OptionDescriptions = new Dictionary<string, string>(OptionDescriptions,
                (OptionDescriptions as Dictionary<string, string>)?.Comparer);
            return clone;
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

        /// <summary>
        /// 深拷貝。
        /// </summary>
        public SectionModel Clone()
        {
            var clone = new SectionModel { Name = Name, Comment = Comment };
            foreach (var key in Keys) clone.Keys.Add(key.Clone());
            return clone;
        }
    }
}