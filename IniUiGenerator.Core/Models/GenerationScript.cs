using IniUiGenerator.Core.Output;
using System.Collections.Generic;

namespace IniUiGenerator.Core.Models
{
    /// <summary>
    /// 產碼腳本。Config 分頁與 Generator 之間的唯一介面。
    /// <para>
    /// 本類別是<b>自足</b>的：所有識別字、座標、尺寸、enum 成員名在產生腳本時就已推導完畢並寫死在裡面。
    /// 因此手上只要有一份腳本就能產碼，不需要原始 ini、也不需要 Config 分頁的狀態。
    /// </para>
    /// </summary>
    public class GenerationScript
    {
        /// <summary>目前唯一支援的結構版本。</summary>
        public const int CurrentSchemaVersion = 5;

        /// <summary>腳本結構版本。與 <see cref="CurrentSchemaVersion"/> 不符時載入會被擋下。</summary>
        public int SchemaVersion { get; set; }

        /// <summary>產出程式碼的 namespace。</summary>
        public string Namespace { get; set; }

        /// <summary>命名基底。僅供顯示與預設檔名，產碼時不由它重推類別名。</summary>
        public string BaseName { get; set; }

        /// <summary>來源 Section 名稱。</summary>
        public string SectionName { get; set; }

        /// <summary>來源 Section 註解。</summary>
        public string SectionComment { get; set; }

        /// <summary>產出的 UserControl 類別名。改這裡就等於改產出的類別名。</summary>
        public string ControlClassName { get; set; }

        /// <summary>產出的 Binder 類別名。</summary>
        public string BinderClassName { get; set; }

        /// <summary>產出的 POCO 類別名。</summary>
        public string SettingClassName { get; set; }

        /// <summary>已算好的排版資訊。Preview 與 Designer 共用同一組數字。</summary>
        public ScriptLayout Layout { get; set; }

        /// <summary>欄位清單，順序即畫面上的列順序。</summary>
        public List<ScriptField> Fields { get; set; }

        /// <summary>
        /// 建立一份空腳本，版本號為 <see cref="CurrentSchemaVersion"/>。
        /// </summary>
        public GenerationScript()
        {
            SchemaVersion = CurrentSchemaVersion;
            Layout = new ScriptLayout();
            Fields = new List<ScriptField>();
        }
    }

    /// <summary>
    /// <see cref="ScriptField.Kind"/> 的合法字串值。
    /// <para>
    /// 腳本裡的型別種類存成字串而非 enum：手改的人不必查 enum 的數字，
    /// 且腳本不該相依 <c>ConfigKind</c>（那是 Analysis 那一段的型別）。
    /// </para>
    /// </summary>
    public static class ScriptKind
    {
        /// <summary>文字，對應 TextBox。</summary>
        public const string Text = "Text";

        /// <summary>整數，對應 NumericUpDown。</summary>
        public const string Int = "Int";

        /// <summary>浮點數，對應帶小數位的 NumericUpDown。</summary>
        public const string Double = "Double";

        /// <summary>布林，對應 CheckBox。</summary>
        public const string Bool = "Bool";

        /// <summary>列舉，對應 ComboBox。</summary>
        public const string Enum = "Enum";

        /// <summary>五種合法值，供驗證使用。</summary>
        public static readonly string[] All = { Text, Int, Double, Bool, Enum };

        /// <summary>
        /// 比對型別種類，忽略大小寫。手改過的腳本可能寫成 <c>int</c> 或 <c>INT</c>。
        /// </summary>
        public static bool Is(string kind, string expected)
        {
            return string.Equals(kind, expected, System.StringComparison.OrdinalIgnoreCase);
        }
    }

    /// <summary>
    /// 腳本層共用的常數。
    /// </summary>
    public static class ScriptDefaults
    {
        /// <summary>
        /// 「無界」在 NumericUpDown 上的實際代替值。
        /// <para>
        /// 不用 <c>decimal.MinValue</c> / <c>MaxValue</c>：值卡在極限時，
        /// 使用者按一下上下鍵就會在 <c>Value ± Increment</c> 那一步溢位。
        /// 1e15 既遠超過設定檔會出現的數字，又留足了運算空間。
        /// </para>
        /// </summary>
        public const decimal UnboundedNumeric = 1000000000000000m;
    }

    /// <summary>
    /// 已算好的排版數字。<see cref="CustomGroupBoxRenderer"/> 與 <see cref="CodeGenerator"/> 只讀不算。
    /// </summary>
    public class ScriptLayout
    {
        /// <summary>GroupBox 外框線到內容的距離，套用於左、右、下三邊。</summary>
        public int Pad { get; set; }

        /// <summary>Label 與輸入控制項之間的間隙。</summary>
        public int LabelGap { get; set; }

        /// <summary>輸入控制項的寬度。</summary>
        public int CtrlWidth { get; set; }

        /// <summary>Label 的固定高度。控制項對齊到 Label 的中線。</summary>
        public int LabelHeight { get; set; }

        /// <summary>
        /// 相鄰兩列 Label 之間的空隙。列距 = <c>LabelHeight</c> + 本值，整個 GroupBox 固定。        /// </summary>
        public int RowMargin { get; set; }

        /// <summary>第一列控制項距離內容區頂端的距離。</summary>
        public int TopMargin { get; set; }

        /// <summary>
        /// GroupBox 內容區的頂端 Y，也就是標題帶佔掉的高度。跟著字型走，預設字型下為 15。
        /// </summary>
        public int ContentTop { get; set; }

        /// <summary>所有 Label 中最寬的那個的寬度。</summary>
        public int LabelWidth { get; set; }

        /// <summary>GroupBox 的欄位名，例 <c>gbxGeneral</c>。</summary>
        public string GroupBoxName { get; set; }

        /// <summary>GroupBox 的標題文字。</summary>
        public string GroupBoxText { get; set; }

        /// <summary>GroupBox 寬度。</summary>
        public int GroupBoxWidth { get; set; }

        /// <summary>GroupBox 高度。</summary>
        public int GroupBoxHeight { get; set; }

        /// <summary>要寫進 Designer 的字型。為 <c>null</c> 時不輸出 Font，維持預設字型的 AutoScale 設定。</summary>
        public ScriptFont Font { get; set; }
    }

    /// <summary>
    /// 產出 UserControl 的字型與對應的 AutoScale 尺寸。
    /// <para>AutoScale 尺寸是量出來的，若寫死預設值，WinForms 會在執行時把已依此字型量好的版面再縮放一次。</para>
    /// </summary>
    public class ScriptFont
    {
        /// <summary>字型家族名稱。</summary>
        public string Name { get; set; }

        /// <summary>字型大小（點）。</summary>
        public float Size { get; set; }

        /// <summary>此字型下的 AutoScaleDimensions 寬。</summary>
        public float AutoScaleWidth { get; set; }

        /// <summary>此字型下的 AutoScaleDimensions 高。</summary>
        public float AutoScaleHeight { get; set; }
    }

    /// <summary>
    /// 單一欄位。對應畫面上一列，也對應產出程式碼的一個控制項屬性、一個事件與一個 POCO 屬性。
    /// </summary>
    public class ScriptField
    {
        /// <summary>ini 原始 key，只用於 tooltip 與產碼註解。</summary>
        public string KeyName { get; set; }

        /// <summary>型別種類，字串形式：<c>Text</c> / <c>Int</c> / <c>Double</c> / <c>Bool</c> / <c>Enum</c>。</summary>
        public string Kind { get; set; }

        /// <summary>屬性名（控制項、Binder 與 POCO 共用），也用來組 <c>{PropertyName}ValueChanged</c> 等成員名。</summary>
        public string PropertyName { get; set; }

        /// <summary>Label 的欄位名。</summary>
        public string LabelName { get; set; }

        /// <summary>Label 顯示文字。</summary>
        public string LabelText { get; set; }

        /// <summary>輸入控制項的欄位名。</summary>
        public string ControlName { get; set; }

        /// <summary>說明文字，用於 tooltip 第二行。空字串時 tooltip 只留第一行。</summary>
        public string Description { get; set; }

        /// <summary>目前值。一律以字串保存，語意依 <see cref="Kind"/> 解讀；Enum 存 <see cref="ScriptEnumOption.Value"/>。</summary>
        public string Content { get; set; }

        /// <summary>
        /// 數值下限。非數值型別、或該側無界時為 <c>null</c>。
        /// <para>
        /// 用 <c>double?</c> 而非 <c>int?</c> 是為了容納 Double；無界寫成 <c>null</c> 而非負無限大，
        /// 因為 JSON 沒有 Infinity 字面值，直接序列化會產出讀不回來的檔案。
        /// </para>
        /// </summary>
        public double? Min { get; set; }

        /// <summary>數值上限。規則同 <see cref="Min"/>。</summary>
        public double? Max { get; set; }

        /// <summary>
        /// 小數位數，僅 Double 用，其餘為 <c>0</c>。同時決定 NumericUpDown 的 <c>Increment</c>。
        /// </summary>
        public int DecimalPlaces { get; set; }

        /// <summary>產出的 enum 型別名。非 Enum 時為 <c>null</c>。</summary>
        public string EnumTypeName { get; set; }

        /// <summary>Enum 候選值。非 Enum 時為 <c>null</c>。</summary>
        public List<ScriptEnumOption> Options { get; set; }

        /// <summary>Label 的絕對座標與尺寸（相對 GroupBox 內部）。</summary>
        public ScriptBounds LabelBounds { get; set; }

        /// <summary>輸入控制項的絕對座標與尺寸（相對 GroupBox 內部）。</summary>
        public ScriptBounds ControlBounds { get; set; }

        /// <summary>
        /// 是否畫出 Label 與輸入控制項。為 <c>false</c> 時 Preview 不畫，產出的 Designer 兩者都設 <c>Visible = false</c>。
        /// <para>
        /// 只管畫面：POCO 屬性、控制項屬性與 Binder 的同步照樣產生，值仍然進得去、讀得出來。
        /// 排版在產 Script 時就已跳過隱藏列（不佔位），所以這裡的座標只是佔個合法值。
        /// </para>
        /// </summary>
        public bool Visible { get; set; }

        /// <summary>
        /// 是否唯讀（看得到但改不了）。為 <c>true</c> 時輸入控制項設 <c>Enabled = false</c>；Label 不動，tooltip 才看得到。
        /// 與 <see cref="Visible"/> 一樣只管畫面。
        /// </summary>
        public bool ReadOnly { get; set; }

        /// <summary>
        /// 建立一個可見且可修改的欄位。手改的腳本漏寫 <c>Visible</c>／<c>ReadOnly</c> 時以此為準。
        /// </summary>
        public ScriptField()
        {
            Visible = true;
            ReadOnly = false;
        }
    }

    /// <summary>
    /// 單一 enum 候選值。ini 原字與產出的 enum 成員名分開存，兩者都可以手改。
    /// </summary>
    public class ScriptEnumOption
    {
        /// <summary>ini 原字，供 Preview 下拉顯示與 <c>Enum.Parse</c> 使用。</summary>
        public string Value { get; set; }

        /// <summary>產出的 enum 成員名。</summary>
        public string Member { get; set; }
    }

    /// <summary>
    /// 絕對座標與尺寸。
    /// </summary>
    public class ScriptBounds
    {
        /// <summary>左上角 X。</summary>
        public int X { get; set; }

        /// <summary>左上角 Y。</summary>
        public int Y { get; set; }

        /// <summary>寬度。</summary>
        public int Width { get; set; }

        /// <summary>高度。</summary>
        public int Height { get; set; }
    }
}