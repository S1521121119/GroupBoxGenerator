using GroupBoxGenerator.Models;
using GroupBoxGenerator.Scripting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GroupBoxGenerator.Controls
{
    /// <summary>
    /// 單一 Section 的屬性編輯器：Editor 分頁改 model，Script 分頁看產出的腳本。
    /// </summary>
    public partial class SectionSetting : UserControl
    {
        /// <summary>屬性表的列順序，與 ini 註解結構的區塊順序一致。</summary>
        private enum PropertyRow
        {
            KeyName = 0,
            Name = 1,
            Type = 2,
            Options = 3,
            Min = 4,
            Max = 5,
            Content = 6,
            Description = 7,
            Visible = 8,
            ReadOnly = 9
        }

        /// <summary>驗證失敗的欄位底色。</summary>
        private static readonly Color InvalidBackColor = Color.LightPink;

        /// <summary>每一列的 Label 與編輯控制項，用於整列顯示／隱藏。</summary>
        private Dictionary<PropertyRow, Control[]> _rowControls;

        /// <summary>目前選取的 Key 中驗證不過的欄位與錯誤訊息。隱藏的列一律不在這裡。</summary>
        private readonly Dictionary<PropertyRow, string> _fieldErrors = new Dictionary<PropertyRow, string>();

        /// <summary>目前編輯中的 Section。</summary>
        private SectionModel _model;

        /// <summary>程式填表期間暫停屬性表的編輯事件，避免把填表當成使用者修改寫回 model。</summary>
        private bool _suspendEditorEvents;

        /// <summary>
        /// 建立空的編輯器，之後以 <see cref="LoadSection"/> 填入資料。
        /// </summary>
        public SectionSetting()
        {
            InitializeComponent();
            InitializePropertyEditors();
        }

        /// <summary>Log 輸出目的地；<c>null</c> 時不記錄。</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action<string> Log { get; set; }

        /// <summary>編輯中的 model（直接就地修改）。</summary>
        [Browsable(false)]
        public SectionModel Model => _model;

        /// <summary>Namespace 欄位（已 Trim）。</summary>
        [Browsable(false)]
        public string Namespace => txtNamespace.Text.Trim();

        /// <summary>BaseName 欄位（已 Trim）。</summary>
        [Browsable(false)]
        public string BaseName => txtBaseName.Text.Trim();

        /// <summary>
        /// 載入一個 Section 並選取第一個 Key。
        /// </summary>
        /// <param name="model">要編輯的 model，修改會直接寫在它身上。</param>
        /// <param name="ns">Namespace。</param>
        /// <param name="baseName">BaseName。</param>
        public void LoadSection(SectionModel model, string ns, string baseName)
        {
            // 先放掉舊 model 再清畫面，清空欄位才不會寫回舊 model。
            _model = null;
            txtSectionName.Clear();
            txtSectionComment.Clear();
            lstKeyList.Items.Clear();
            ClearPropertyEditors();

            txtNamespace.Text = ns;
            txtBaseName.Text = baseName;
            if (model == null) return;

            txtSectionName.Text = model.Name;
            txtSectionComment.Text = model.Comment;
            _model = model;

            foreach (var key in model.Keys) lstKeyList.Items.Add(key.KeyName);
            if (lstKeyList.Items.Count > 0) lstKeyList.SelectedIndex = 0;
        }

        /// <summary>
        /// 依目前內容產生腳本，依序檢查標紅欄位、BaseName、腳本驗證。成功時同步更新 Script 分頁。
        /// </summary>
        /// <param name="script">成功時的腳本，失敗時為 <c>null</c>。</param>
        /// <param name="errors">失敗原因。</param>
        /// <returns>全部通過時為 <c>true</c>。</returns>
        public bool TryBuildScript(out GenerationScript script, out IList<string> errors)
        {
            script = null;
            errors = new List<string>();

            if (_model == null)
            {
                errors.Add("no section");
            }
            else if (LogFieldErrors())
            {
                var keyName = SelectedKey().KeyName;
                foreach (var error in _fieldErrors.Values) errors.Add(keyName + ": " + error);
            }
            else if (!NamingHelper.IsValidIdentifier(BaseName))
            {
                errors.Add("BaseName '" + BaseName + "' is not a valid identifier");
            }
            else
            {
                var built = ScriptBuilder.Build(_model, Namespace, BaseName, Font);
                if (ScriptValidator.Validate(built, out errors)) script = built;
            }

            txtScript.Text = script == null
                ? string.Join(Environment.NewLine, errors.Select(x => "ERROR " + x))
                : ScriptSerializer.ToXml(script);
            txtScript.Select(0, 0);
            return script != null;
        }

        /// <summary>
        /// 切到 Script 分頁時依目前內容重新產生腳本文字。
        /// </summary>
        private void TabConfigView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabConfigView.SelectedTab == tpgScript) TryBuildScript(out _, out _);
        }

        private void WriteLog(string line)
        {
            Log?.Invoke(line);
        }

        /// <summary>
        /// 屬性表的初始設定：填 Type 下拉的候選值、建立列與控制項的對照，並清空所有欄位。
        /// </summary>
        private void InitializePropertyEditors()
        {
            cmbPropType.Items.AddRange(Enum.GetNames(typeof(ValueKind)));

            _rowControls = new Dictionary<PropertyRow, Control[]>
            {
                { PropertyRow.KeyName, new Control[] { lblPropKeyName, txtPropKeyName } },
                { PropertyRow.Name, new Control[] { lblPropName, txtPropName } },
                { PropertyRow.Type, new Control[] { lblPropType, cmbPropType } },
                { PropertyRow.Options, new Control[] { lblPropOptions, txtPropOptions } },
                { PropertyRow.Min, new Control[] { lblPropMin, txtPropMin } },
                { PropertyRow.Max, new Control[] { lblPropMax, txtPropMax } },
                { PropertyRow.Content, new Control[] { lblPropContent, pnlPropContent } },
                { PropertyRow.Description, new Control[] { lblPropDescription, txtPropDescription } },
                { PropertyRow.Visible, new Control[] { lblPropVisible, chkPropVisible } },
                { PropertyRow.ReadOnly, new Control[] { lblPropReadOnly, chkPropReadOnly } }
            };

            ClearPropertyEditors();
        }

        /// <summary>
        /// 清空屬性表並停用整個面板。沒有選取 Key 時使用。
        /// </summary>
        private void ClearPropertyEditors()
        {
            _suspendEditorEvents = true;
            try
            {
                txtPropKeyName.Clear();
                txtPropName.Clear();
                cmbPropType.SelectedIndex = -1;
                txtPropOptions.Clear();
                txtPropMin.Clear();
                txtPropMax.Clear();
                txtPropContent.Clear();
                cmbPropContent.Items.Clear();
                chkPropContent.Checked = false;
                ShowContentEditor(txtPropContent);
                txtPropDescription.Clear();
                chkPropVisible.Checked = false;
                chkPropReadOnly.Checked = false;
                ClearFieldMarks();
            }
            finally
            {
                _suspendEditorEvents = false;
            }

            pnlValueProperty.Enabled = false;
        }

        /// <summary>
        /// 切換選取的 Key 時，把該 Key 的十個屬性填進屬性表，並立即驗證一次。
        /// </summary>
        private void LstKeyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            var key = SelectedKey();
            if (key == null)
            {
                ClearPropertyEditors();
                return;
            }

            _suspendEditorEvents = true;
            try
            {
                txtPropKeyName.Text = key.KeyName;
                txtPropName.Text = key.Name;
                cmbPropType.SelectedItem = key.Kind.ToString();
                txtPropOptions.Text = string.Join(",", key.Options);
                txtPropMin.Text = KindRules.FormatBound(key.Min);
                txtPropMax.Text = KindRules.FormatBound(key.Max);
                txtPropDescription.Text = key.Description;
                chkPropVisible.Checked = key.Visible;
                chkPropReadOnly.Checked = key.ReadOnly;

                ApplyContentEditor(key);
                ApplyRowVisibility(key);
                ClearFieldMarks();
                RevalidateRows(key);
            }
            finally
            {
                _suspendEditorEvents = false;
            }

            pnlValueProperty.Enabled = true;
        }

        /// <summary>
        /// 依 Type 決定 Content 用哪一種編輯控制項：Enum 用下拉、Bool 用勾選框、其餘用文字框。
        /// <para>
        /// <b>Enum 但還沒填 Options 時走文字框</b>，不是空下拉。把 Type 從 Text 改成 Enum 的當下
        /// 一定還沒有候選值，這時給一個空的下拉等於把人關進死路：
        /// 下拉選不到東西、原本的值也看不到，而 Content 又永遠驗不過。
        /// 文字框至少留著原值，等 Options 填好再換成下拉。
        /// </para>
        /// </summary>
        private void ApplyContentEditor(KeyModel key)
        {
            if (key.Kind == ValueKind.Enum && key.Options.Count > 0)
            {
                cmbPropContent.BeginUpdate();
                cmbPropContent.Items.Clear();
                foreach (var option in key.Options) cmbPropContent.Items.Add(option);
                cmbPropContent.EndUpdate();
                cmbPropContent.SelectedIndex = key.Options.IndexOf(key.Content);
                ShowContentEditor(cmbPropContent);
            }
            else if (key.Kind == ValueKind.Bool)
            {
                ScriptValidator.TryParseBool(key.Content, out bool parsed);
                chkPropContent.Checked = parsed;
                ShowContentEditor(chkPropContent);
            }
            else
            {
                var text = key.Content ?? string.Empty;
                // 內容沒變就不重設，免得游標被移到開頭。
                if (txtPropContent.Text != text) txtPropContent.Text = text;
                ShowContentEditor(txtPropContent);
            }
        }

        /// <summary>
        /// Content 的三種編輯控制項只顯示 <paramref name="editor"/> 這一個。
        /// </summary>
        private void ShowContentEditor(Control editor)
        {
            txtPropContent.Visible = editor == txtPropContent;
            cmbPropContent.Visible = editor == cmbPropContent;
            chkPropContent.Visible = editor == chkPropContent;
        }

        /// <summary>
        /// 依 Type 隱藏用不到的列：Options 只給 Enum、Min/Max 只給數值型別。
        /// 適用性判斷一律問 <see cref="RowApplies"/>，與 ToPlain 的區塊取捨共用 <see cref="KindRules"/>。
        /// </summary>
        private void ApplyRowVisibility(KeyModel key)
        {
            SetRowVisible(PropertyRow.Options, RowApplies(PropertyRow.Options, key.Kind));
            SetRowVisible(PropertyRow.Min, RowApplies(PropertyRow.Min, key.Kind));
            SetRowVisible(PropertyRow.Max, RowApplies(PropertyRow.Max, key.Kind));
        }

        /// <summary>
        /// 某一列對指定型別是否有意義。沒有意義的列會被隱藏，也不參與驗證。
        /// </summary>
        private static bool RowApplies(PropertyRow row, ValueKind kind)
        {
            switch (row)
            {
                case PropertyRow.Options:
                    return KindRules.UsesOptions(kind);

                case PropertyRow.Min:
                case PropertyRow.Max:
                    return KindRules.UsesRange(kind);

                default:
                    return true;
            }
        }

        /// <summary>
        /// 設定單列（Label + 編輯控制項）是否顯示。隱藏時順手清掉錯誤標記，免得看不見的紅底擋住 Rendering。
        /// <para>
        /// 各列的 RowStyle 都是 AutoSize，整列控制項隱藏後該列高度自動歸零，Tab 也會跳過它。
        /// </para>
        /// </summary>
        private void SetRowVisible(PropertyRow row, bool visible)
        {
            foreach (var control in _rowControls[row]) control.Visible = visible;
            if (!visible) MarkField(row, null);
        }

        /// <summary>
        /// 取目前選取的 Key，未選取時回傳 <c>null</c>。
        /// </summary>
        private KeyModel SelectedKey()
        {
            if (_model == null) return null;
            var index = lstKeyList.SelectedIndex;
            if (index < 0 || index >= _model.Keys.Count) return null;
            return _model.Keys[index];
        }

        /// <summary>
        /// 取某一列目前的文字。Options／Min／Max 讀文字框的原文（要能驗出「解析不了」）；
        /// Content 讀 model，因為它的編輯控制項會隨 Type 換成下拉或勾選框，而 model 隨時與畫面同步。
        /// </summary>
        private string ValueText(PropertyRow row)
        {
            switch (row)
            {
                case PropertyRow.Options:
                    return txtPropOptions.Text;

                case PropertyRow.Min:
                    return txtPropMin.Text;

                case PropertyRow.Max:
                    return txtPropMax.Text;

                case PropertyRow.Content:
                    var key = SelectedKey();
                    return key == null || key.Content == null ? string.Empty : key.Content;

                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// 會被標紅的編輯控制項。Content 三種控制項一起標，換型別後紅底才不會停在看不見的那一個上。
        /// </summary>
        private Control[] MarkableEditors(PropertyRow row)
        {
            switch (row)
            {
                case PropertyRow.Options:
                    return new Control[] { txtPropOptions };

                case PropertyRow.Min:
                    return new Control[] { txtPropMin };

                case PropertyRow.Max:
                    return new Control[] { txtPropMax };

                case PropertyRow.Content:
                    return new Control[] { txtPropContent, cmbPropContent, chkPropContent };

                default:
                    return new Control[0];
            }
        }

        /// <summary>
        /// 依驗證結果更新單一欄位的紅底與錯誤提示（滑鼠停在欄位上可看到錯誤訊息）。
        /// </summary>
        /// <param name="row">要標記的列。</param>
        /// <param name="error">錯誤訊息；<c>null</c> 代表合法，會清掉既有標記。</param>
        private void MarkField(PropertyRow row, string error)
        {
            if (error == null) _fieldErrors.Remove(row);
            else _fieldErrors[row] = error;

            foreach (var editor in MarkableEditors(row))
            {
                // Color.Empty 代表回到控制項自己的預設底色。
                editor.BackColor = error == null ? Color.Empty : InvalidBackColor;
                tipKeyInfo.SetToolTip(editor, error);
            }
        }

        /// <summary>
        /// 清掉所有欄位的錯誤標記。
        /// </summary>
        private void ClearFieldMarks()
        {
            foreach (PropertyRow row in Enum.GetValues(typeof(PropertyRow))) MarkField(row, null);
        }

        /// <summary>
        /// 重驗目前型別下所有可能出錯的列。
        /// <para>
        /// 這些欄位彼此牽連——改 Type 會讓 Content 失效、填好 Options 又會讓它復活、
        /// 改 Min 可能把 Content 擠出範圍。只驗剛編輯的那一格，紅底就會停在過期的狀態。
        /// </para>
        /// </summary>
        private void RevalidateRows(KeyModel key)
        {
            var rows = new[] { PropertyRow.Options, PropertyRow.Min, PropertyRow.Max, PropertyRow.Content };

            foreach (var row in rows)
            {
                MarkField(row, RowApplies(row, key.Kind) ? ValidateField(row, key) : null);
            }
        }

        /// <summary>
        /// 驗證單一欄位目前的值。合法時回傳 <c>null</c>，否則回傳錯誤訊息。
        /// </summary>
        private string ValidateField(PropertyRow row, KeyModel key)
        {
            var text = ValueText(row);

            switch (row)
            {
                case PropertyRow.Options:
                    if (KindRules.UsesOptions(key.Kind) && SplitOptions(text).Count == 0)
                        return "Type is Enum but Options is empty";
                    return null;

                case PropertyRow.Min:
                case PropertyRow.Max:
                    if (!KindRules.UsesRange(key.Kind)) return null;
                    double bound;
                    if (!KindRules.TryParseBound(text, out bound))
                        return "'" + text + "' is not a valid number (use -Inf / Inf for unbounded)";
                    var min = row == PropertyRow.Min ? bound : BoundOr(PropertyRow.Min, KindRules.DefaultMin(key.Kind));
                    var max = row == PropertyRow.Max ? bound : BoundOr(PropertyRow.Max, KindRules.DefaultMax(key.Kind));
                    if (min > max)
                        return "Min " + KindRules.FormatBound(min) + " is greater than Max " + KindRules.FormatBound(max);
                    return null;

                case PropertyRow.Content:
                    return ValidateContent(key.Kind, text);

                default:
                    return null;
            }
        }

        /// <summary>
        /// 驗證 Content 是否轉得成 Type 對應的型別。
        /// </summary>
        private string ValidateContent(ValueKind kind, string text)
        {
            switch (kind)
            {
                case ValueKind.Enum:
                    if (!SplitOptions(ValueText(PropertyRow.Options)).Contains(text))
                        return "Content '" + text + "' not in Options";
                    return null;

                case ValueKind.Int:
                    int integer;
                    if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out integer))
                        return "Content '" + text + "' is not a valid int";
                    return CheckRange(kind, integer, text);

                case ValueKind.Double:
                    double real;
                    if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out real))
                        return "Content '" + text + "' is not a valid number";
                    return CheckRange(kind, real, text);

                case ValueKind.Bool:
                    if (!ScriptValidator.TryParseBool(text, out bool parsed))
                        return "Content '" + text + "' is not a valid bool";
                    return null;

                default:
                    return null;
            }
        }

        /// <summary>
        /// 檢查數值是否落在 Min/Max 之間。
        /// </summary>
        private string CheckRange(ValueKind kind, double value, string text)
        {
            var min = BoundOr(PropertyRow.Min, KindRules.DefaultMin(kind));
            var max = BoundOr(PropertyRow.Max, KindRules.DefaultMax(kind));
            if (value < min || value > max)
            {
                return "Content " + text + " is outside ["
                    + KindRules.FormatBound(min) + ", " + KindRules.FormatBound(max) + "]";
            }
            return null;
        }

        /// <summary>
        /// Section 註解一改就寫回 model。
        /// </summary>
        private void TxtSectionComment_TextChanged(object sender, EventArgs e)
        {
            if (_model == null) return;

            _model.Comment = txtSectionComment.Text;
        }

        /// <summary>
        /// 文字框一改就寫回 model 並重驗，解析不了的欄位立即變紅底。
        /// <para>
        /// <b>不擋輸入、也不擋游標離開</b>。有些欄位的問題根本不在自己身上——把 Type 改成 Enum 之後
        /// Content 一定驗不過，要修好它得先去填 Options。所以只標紅、讓人自由移動；
        /// 真正的關卡是 <see cref="TryBuildScript"/>。
        /// </para>
        /// </summary>
        private void PropertyText_TextChanged(object sender, EventArgs e)
        {
            if (_suspendEditorEvents) return;

            var key = SelectedKey();
            if (key == null) return;

            if (sender == txtPropName)
            {
                key.Name = txtPropName.Text;
            }
            else if (sender == txtPropDescription)
            {
                key.Description = txtPropDescription.Text;
            }
            else if (sender == txtPropContent)
            {
                key.Content = txtPropContent.Text;
            }
            else if (sender == txtPropMin)
            {
                key.Min = BoundOr(PropertyRow.Min, KindRules.DefaultMin(key.Kind));
            }
            else if (sender == txtPropMax)
            {
                key.Max = BoundOr(PropertyRow.Max, KindRules.DefaultMax(key.Kind));
            }
            else if (sender == txtPropOptions)
            {
                key.Options = SplitOptions(txtPropOptions.Text);
                // Content 下拉的候選來源就是這裡，改完必須重建，否則下拉會停在舊清單。
                RefreshRows(key, false);
                return;
            }

            RevalidateRows(key);
        }

        /// <summary>
        /// Type 下拉一選就換型別並重建屬性表。
        /// </summary>
        private void CmbPropType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suspendEditorEvents) return;

            var key = SelectedKey();
            if (key == null) return;

            var kind = ParseKind(cmbPropType.SelectedItem as string, key.Kind);
            if (kind == key.Kind) return;

            key.Kind = kind;
            // 換型別等於換一組邊界慣例（Int 用 int 極值、Double 用 ±Inf），舊值留著只會誤導。
            key.Min = KindRules.DefaultMin(key.Kind);
            key.Max = KindRules.DefaultMax(key.Kind);
            RefreshRows(key, true);
        }

        /// <summary>
        /// Enum 的 Content 下拉一選就寫回 model。
        /// </summary>
        private void CmbPropContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suspendEditorEvents) return;

            var key = SelectedKey();
            if (key == null || !(cmbPropContent.SelectedItem is string selected)) return;

            key.Content = selected;
            RevalidateRows(key);
        }

        /// <summary>
        /// Visible／ReadOnly 與 Bool 的 Content 勾選框一改就寫回 model。
        /// </summary>
        private void PropertyCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (_suspendEditorEvents) return;

            var key = SelectedKey();
            if (key == null) return;

            if (sender == chkPropVisible)
            {
                key.Visible = chkPropVisible.Checked;
            }
            else if (sender == chkPropReadOnly)
            {
                key.ReadOnly = chkPropReadOnly.Checked;
            }
            else if (sender == chkPropContent)
            {
                key.Content = BoolText(chkPropContent.Checked);
                RevalidateRows(key);
            }
        }

        /// <summary>
        /// 離開會驗證的欄位時，若仍不合法就寫一行 Log。
        /// 放在離開而不是 TextChanged：逐字輸入的中間狀態（例如只打了一個負號）不該洗版。
        /// </summary>
        private void PropertyEditor_Leave(object sender, EventArgs e)
        {
            var key = SelectedKey();
            if (key == null) return;

            PropertyRow row;
            if (sender == txtPropOptions) row = PropertyRow.Options;
            else if (sender == txtPropMin) row = PropertyRow.Min;
            else if (sender == txtPropMax) row = PropertyRow.Max;
            else row = PropertyRow.Content;

            if (_fieldErrors.TryGetValue(row, out string error)) WriteLog("ERROR " + key.KeyName + ": " + error);
        }

        /// <summary>
        /// 重建 Content 的編輯控制項、套用列可見性，最後重驗。填表期間關掉事件避免遞迴。
        /// </summary>
        /// <param name="key">目前選取的 Key。</param>
        /// <param name="typeChanged">
        /// 是否剛換過型別。是的話把 Min/Max 兩格同步成 <paramref name="key"/> 的新值，
        /// Bool 的 Content 也同步回 model（勾選框只有 True/False，畫面與 model 不能各說各話）。
        /// </param>
        private void RefreshRows(KeyModel key, bool typeChanged)
        {
            _suspendEditorEvents = true;
            try
            {
                if (typeChanged)
                {
                    txtPropMin.Text = KindRules.FormatBound(key.Min);
                    txtPropMax.Text = KindRules.FormatBound(key.Max);
                }

                ApplyContentEditor(key);
                if (typeChanged && key.Kind == ValueKind.Bool) key.Content = BoolText(chkPropContent.Checked);

                ApplyRowVisibility(key);
                RevalidateRows(key);
            }
            finally
            {
                _suspendEditorEvents = false;
            }
        }

        /// <summary>
        /// 屬性表若還有標紅的欄位，逐一寫進 Log。隱藏的列不算，那些欄位對目前 Type 沒有意義
        /// （隱藏時已由 <see cref="SetRowVisible"/> 清掉標記）。
        /// </summary>
        /// <returns>有任何不合法的欄位時為 <c>true</c>。</returns>
        private bool LogFieldErrors()
        {
            var key = SelectedKey();
            if (key == null || _fieldErrors.Count == 0) return false;

            foreach (var error in _fieldErrors.Values) WriteLog("ERROR " + key.KeyName + ": " + error);
            return true;
        }

        /// <summary>
        /// 布林值在 ini 註解上的寫法：<c>True</c>／<c>False</c>。
        /// </summary>
        private static string BoolText(bool value)
        {
            return value ? "True" : "False";
        }

        /// <summary>
        /// 解析 Type 文字，失敗時退回原本的型別。
        /// </summary>
        private static ValueKind ParseKind(string text, ValueKind fallback)
        {
            return Enum.TryParse(text, true, out ValueKind kind) ? kind : fallback;
        }

        /// <summary>
        /// 讀某一列的邊界值，讀不出來時退回指定值。
        /// </summary>
        private double BoundOr(PropertyRow row, double fallback)
        {
            return KindRules.TryParseBound(ValueText(row), out double value) ? value : fallback;
        }

        /// <summary>
        /// 把逗號分隔的候選清單切成集合，去掉空白項與重複項。
        /// </summary>
        private static IList<string> SplitOptions(string text)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text)) return result;

            foreach (var raw in text.Split(','))
            {
                var option = raw.Trim();
                if (option.Length > 0 && !result.Contains(option)) result.Add(option);
            }
            return result;
        }
    }
}