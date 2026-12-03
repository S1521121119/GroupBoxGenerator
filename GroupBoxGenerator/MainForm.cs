using GroupBoxGenerator.Controls;
using GroupBoxGenerator.Ini;
using GroupBoxGenerator.Models;
using GroupBoxGenerator.Output;
using GroupBoxGenerator.Scripting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace GroupBoxGenerator
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializePropertyEditors();
            _splitBarPosition = new Size((int)(splBody.Width * 0.64), (int)(splBody.Height * 0.64));
            Caption = "GroupBox Generator";
            Title = "GroupBox Generator";
            Version = Assembly.GetExecutingAssembly().GetName().Version;
            ReleaseDate = File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location);
            SubPanelStatus = SubPanelMode.Docked;
            SubPanelLayout = Orientation.Vertical;
            UpdateCommandState();
        }

        #region Framework

        public enum SubPanelMode
        {
            Hidden,
            Docked,
            Floating
        }

        private Form _floatingForm;
        private bool _subPanelFloating = false;
        private SubPanelMode _subPanelMode = SubPanelMode.Docked;
        private SubPanelMode _previousSubPanelMode = SubPanelMode.Docked;
        private Orientation _panelLayout = Orientation.Horizontal;
        private Size _splitBarPosition;

        public string Caption
        {
            get => Text;
            set => Text = value;
        }

        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        public Version Version
        {
            get
            {
                if (Version.TryParse(tslblVersionValue.Text, out var ver))
                    return ver;
                return new Version(0, 0);
            }
            set => tslblVersionValue.Text = value.ToString();
        }

        public DateTime ReleaseDate
        {
            get
            {
                DateTime.TryParse(tslblReleaseDateValue.Text, out var dt);
                return dt;
            }
            set => tslblReleaseDateValue.Text = value.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public Orientation SubPanelLayout
        {
            get => _panelLayout;
            set => ApplyLayout(value);
        }

        public SubPanelMode SubPanelStatus
        {
            get => _subPanelMode;
            set => ApplyPanelMode(value);
        }

        private void SetSubPanelVisible(bool visible)
        {
            splBody.Panel2Collapsed = !visible;
            tsmiLayoutHorizontal.Enabled = visible;
            tsmiLayoutVertical.Enabled = visible;
        }

        private void ApplySubPanelFloating(bool floating)
        {
            splBody.Panel2Collapsed = floating;
            tsmiLayoutHorizontal.Enabled = !floating;
            tsmiLayoutVertical.Enabled = !floating;
        }

        private void SetFloatingPanel(bool floating)
        {
            if (floating == _subPanelFloating) return;
            _subPanelFloating = floating;

            if (_subPanelFloating)
            {
                // 建立浮動窗，把 Panel 移進去
                if (_floatingForm == null || _floatingForm.IsDisposed)
                {
                    _floatingForm = new Form
                    {
                        Text = "Sub Panel",
                        StartPosition = FormStartPosition.CenterParent,
                        FormBorderStyle = FormBorderStyle.Sizable,
                        MinimizeBox = true,
                        MaximizeBox = true,
                        Size = splBody.Size,
                    };

                    pnlInformation.Parent?.Controls.Remove(pnlInformation);
                    pnlInformation.Dock = DockStyle.Fill;
                    _floatingForm.Controls.Add(pnlInformation);

                    _floatingForm.FormClosing += FloatingForm_FormClosing;
                    _floatingForm.Show(this);
                }
                ApplySubPanelFloating(true);
            }
            else
            {
                // 關閉浮動，把 Panel 收回去
                if (_floatingForm != null && !_floatingForm.IsDisposed)
                {
                    _floatingForm.FormClosing -= FloatingForm_FormClosing;
                    _floatingForm.Controls.Remove(pnlInformation);
                    _floatingForm.Close();
                    _floatingForm = null;
                }

                if (pnlInformation.Parent != splBody.Panel2)
                {
                    pnlInformation.Parent?.Controls.Remove(pnlInformation);
                    pnlInformation.Dock = DockStyle.Fill;
                    splBody.Panel2.Controls.Add(pnlInformation);
                }
                ApplySubPanelFloating(false);
            }
        }

        private void FloatingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _floatingForm.Controls.Remove(pnlInformation);
            pnlInformation.Dock = DockStyle.Fill;
            splBody.Panel2.Controls.Add(pnlInformation);
            _floatingForm = null;
            _subPanelFloating = false;

            ApplySubPanelFloating(false);

            SubPanelStatus = _previousSubPanelMode;
        }

        private void ApplyLayout(Orientation layout)
        {
            if (layout == _panelLayout) return;
            _panelLayout = layout;

            switch (layout)
            {
                case Orientation.Vertical:
                    splBody.Panel2Collapsed = false;
                    splBody.Orientation = Orientation.Horizontal;
                    tsmiLayoutHorizontal.Checked = false;
                    tsmiLayoutVertical.Checked = true;
                    tsmiLayoutHorizontal.Enabled = true;
                    tsmiLayoutVertical.Enabled = true;
                    break;

                case Orientation.Horizontal:
                    splBody.Panel2Collapsed = false;
                    splBody.Orientation = Orientation.Vertical;
                    tsmiLayoutHorizontal.Checked = true;
                    tsmiLayoutVertical.Checked = false;
                    tsmiLayoutHorizontal.Enabled = true;
                    tsmiLayoutVertical.Enabled = true;
                    break;
            }
        }

        private void ApplyPanelMode(SubPanelMode mode)
        {
            if (_subPanelMode == mode) return;
            _subPanelMode = mode;

            tsmiSubPanelHidden.Checked = _subPanelMode == SubPanelMode.Hidden;
            tsmiSubPanelDocked.Checked = _subPanelMode == SubPanelMode.Docked;
            tsmiSubPanelFloating.Checked = _subPanelMode == SubPanelMode.Floating;

            switch (mode)
            {
                case SubPanelMode.Hidden:
                    _previousSubPanelMode = _subPanelMode;
                    SetSubPanelVisible(false);
                    SetFloatingPanel(false);
                    break;

                case SubPanelMode.Docked:
                    _previousSubPanelMode = _subPanelMode;
                    SetSubPanelVisible(true);
                    SetFloatingPanel(false);
                    break;

                case SubPanelMode.Floating:
                    SetSubPanelVisible(false);
                    SetFloatingPanel(true);
                    break;
            }
        }

        private void TsmiLayoutChange_Click(object sender, EventArgs e)
        {
            var selectItem = (sender as ToolStripMenuItem).Name;

            if (SubPanelLayout == Orientation.Horizontal)
                _splitBarPosition = new Size(splBody.SplitterDistance, _splitBarPosition.Height);
            else if (SubPanelLayout == Orientation.Vertical)
                _splitBarPosition = new Size(_splitBarPosition.Width, splBody.SplitterDistance);

            if (selectItem == tsmiLayoutVertical.Name)
            {
                SubPanelLayout = Orientation.Vertical;
                splBody.SplitterDistance = _splitBarPosition.Height;
            }
            else if (selectItem == tsmiLayoutHorizontal.Name)
            {
                SubPanelLayout = Orientation.Horizontal;
                splBody.SplitterDistance = _splitBarPosition.Width;
            }
        }

        private void TsmiSubPanelMode_Click(object sender, EventArgs e)
        {
            var selectItem = (sender as ToolStripMenuItem).Name;

            if (selectItem == tsmiSubPanelHidden.Name)
            {
                SubPanelStatus = SubPanelMode.Hidden;
            }
            else if (selectItem == tsmiSubPanelDocked.Name)
            {
                SubPanelStatus = SubPanelMode.Docked;
            }
            else if (selectItem == tsmiSubPanelFloating.Name)
            {
                SubPanelStatus = SubPanelMode.Floating;
            }
        }

        #endregion Framework

        #region Analysis / Rendering / Generator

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

        /// <summary>Analysis 的結果，餵 Config 分頁，也是 ToPlain 的來源。</summary>
        private SectionModel _model;

        /// <summary>目前的 Script，Generator 與 Copy 的唯一輸入。</summary>
        private GenerationScript _script;

        /// <summary>程式填表期間暫停屬性表的編輯事件，避免把填表當成使用者修改寫回 model。</summary>
        private bool _suspendEditorEvents;

        /// <summary>
        /// 上一次 Analysis／Update 時 <c>txtTextContent</c> 的內容。
        /// 目前內容與它相同，代表重新 Analysis 只會得到一樣的結果，btnAnalysis 停用。
        /// </summary>
        private string _analyzedText = string.Empty;

        /// <summary>
        /// 上一次 Analysis／Update 時的基準：model 反寫成的 ini 文字，以及 Namespace／BaseName。
        /// 目前狀態與基準不同，才有 Update 的價值。
        /// <para>
        /// 用 <see cref="IniWriter.Write"/> 的產物當比較基準，而不是記一個「改過」的旗標：
        /// 改回原值時按鈕會自動變回停用；且 ini 不會寫出的欄位（例如非 Enum 的 Options）
        /// 對 Script 也沒有影響，不該讓按鈕亮起來。
        /// </para>
        /// </summary>
        private string _baselineIni;

        /// <summary>上一次 Analysis／Update 時的 Namespace。</summary>
        private string _baselineNamespace;

        /// <summary>上一次 Analysis／Update 時的 BaseName。</summary>
        private string _baselineBaseName;

        /// <summary>
        /// Analysis 成功後、尚未 Update 過。期間 btnUpdate 一律啟用，
        /// 讓剛分析完的 ini 不必先改任何東西，就能直接 Update 成標準的註解結構。
        /// <para>
        /// 刻意不算進 <see cref="HasPendingChanges"/>：那是「放棄修改」警告的依據，
        /// 只分析過、沒動過任何欄位，重新 Analysis 不該跳警告。
        /// </para>
        /// </summary>
        private bool _awaitingFirstUpdate;

        /// <summary>
        /// 寫一行 Log 到 <c>rtxLogBox</c>。格式為時間戳 + Tab + 內容。
        /// </summary>
        /// <param name="line">要記錄的內容。</param>
        public void Log(string line)
        {
            rtxLogBox.AppendText(string.Format("[{0:yyyy-MM-dd HH:mm:ss.fff}]\t{1}{2}",
                DateTime.Now, line, Environment.NewLine));
            rtxLogBox.ScrollToCaret();
        }

        /// <summary>
        /// 依「內容有沒有改變」更新 btnAnalysis／btnUpdate／tbAnalysisResult 的啟用狀態。
        /// <list type="bullet">
        /// <item><c>tbAnalysisResult</c>：有 model 或有 Script（例如只 Load Script）才啟用。</item>
        /// <item><c>btnAnalysis</c>：<c>txtTextContent</c> 與上一次 Analysis／Update 的內容不同才啟用。</item>
        /// <item><c>btnUpdate</c>：Analysis 後尚未 Update 過（見 <see cref="_awaitingFirstUpdate"/>），
        /// 或 Config 分頁的內容與基準不同（見 <see cref="HasPendingChanges"/>）才啟用。</item>
        /// </list>
        /// </summary>
        private void UpdateCommandState()
        {
            tbAnalysisResult.Enabled = _model != null || _script != null;
            btnAnalysis.Enabled = !string.Equals(txtTextContent.Text, _analyzedText, StringComparison.Ordinal);
            btnUpdate.Enabled = _model != null && (_awaitingFirstUpdate || HasPendingChanges());
        }

        /// <summary>
        /// Config 分頁是否有尚未 Update 的修改：model 反寫的 ini 文字（含 Section 註解與各 Key 屬性）、
        /// Namespace、BaseName 任一與基準不同。
        /// </summary>
        private bool HasPendingChanges()
        {
            if (_model == null) return false;

            return !string.Equals(IniWriter.Write(_model), _baselineIni, StringComparison.Ordinal)
                || !string.Equals(txtNamespace.Text.Trim(), _baselineNamespace, StringComparison.Ordinal)
                || !string.Equals(txtBaseName.Text.Trim(), _baselineBaseName, StringComparison.Ordinal);
        }

        /// <summary>
        /// 以目前的 <c>txtTextContent</c>、model、Namespace、BaseName 當新的比較基準。Analysis／Update 成功後呼叫。
        /// </summary>
        private void ResetChangeBaseline()
        {
            _analyzedText = txtTextContent.Text;
            _baselineIni = _model == null ? null : IniWriter.Write(_model);
            _baselineNamespace = txtNamespace.Text.Trim();
            _baselineBaseName = txtBaseName.Text.Trim();
        }

        /// <summary>
        /// <c>txtTextContent</c>／<c>txtNamespace</c>／<c>txtBaseName</c> 一改就重算按鈕狀態。
        /// </summary>
        private void ChangeTracking_TextChanged(object sender, EventArgs e)
        {
            UpdateCommandState();
        }

        /// <summary>
        /// Section 註解一改就寫回 model。Update 時會隨 <see cref="IniWriter.Write"/> 寫回 ini 文字，
        /// 也因此會被 <see cref="HasPendingChanges"/> 視為修改。
        /// </summary>
        private void TxtSectionComment_TextChanged(object sender, EventArgs e)
        {
            if (_model == null) return;

            _model.Comment = txtSectionComment.Text;
            UpdateCommandState();
        }

        /// <summary>
        /// 解析 <c>txtTextContent</c> 的 ini 文字，填滿 Config 分頁，接著自動跑一次 Rendering。
        /// <para>
        /// 自動 Rendering 刻意<b>不切分頁</b>：Analysis 的重點是讓人看 Config，
        /// 跳去 Preview 反而打斷檢視。要看畫面就自己按 Rendering。
        /// </para>
        /// </summary>
        private void BtnAnalysis_Click(object sender, EventArgs e)
        {
            if (HasPendingChanges() && MessageBox.Show(this,
                    "Config 分頁有尚未 Update 的修改，重新 Analysis 會放棄這些修改。" + Environment.NewLine + "要繼續嗎？",
                    "Analysis", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                Log("Analysis cancelled (pending changes kept)");
                return;
            }

            txtTextContent.BackColor = SystemColors.Window;
            Log("Analysis start");

            // 先放掉舊 model 再清畫面，清空 txtSectionComment 才不會把空字串寫回舊 model。
            _model = null;
            _awaitingFirstUpdate = false;
            txtSectionName.Clear();
            txtSectionComment.Clear();
            lstKeyList.Items.Clear();
            ClearPropertyEditors();

            var model = IniAnalyzer.Parse(txtTextContent.Text, out IList<string> warnings);
            foreach (var warning in warnings) Log(warning);

            if (model == null)
            {
                txtTextContent.BackColor = Color.LightPink;
                // 舊 Script 屬於上一份 ini，留著會讓 Preview／Copy／Export 對著已經不存在的內容動作。
                SetScript(null);
                RenderPreview();
                Log("Analysis aborted");
                // 同一份文字再分析一次也只會失敗，所以失敗也算「分析過」，等文字改了才再開放。
                ResetChangeBaseline();
                UpdateCommandState();
                return;
            }

            _model = model;
            txtSectionName.Text = model.Name;
            txtSectionComment.Text = model.Comment;
            txtNamespace.Text = "CustomSetting";
            txtBaseName.Text = NamingHelper.ToSafeIdentifier(model.Name);

            foreach (var key in model.Keys) lstKeyList.Items.Add(key.KeyName);
            if (lstKeyList.Items.Count > 0) lstKeyList.SelectedIndex = 0;

            Log("Analysis done");
            ResetChangeBaseline();
            _awaitingFirstUpdate = true;
            RunRendering(false);
            UpdateCommandState();
        }

        /// <summary>
        /// 屬性表的初始設定：填 Type 下拉的候選值、建立列與控制項的對照，並清空所有欄位。
        /// </summary>
        private void InitializePropertyEditors()
        {
            cboPropType.Items.AddRange(Enum.GetNames(typeof(ValueKind)));

            _rowControls = new Dictionary<PropertyRow, Control[]>
            {
                { PropertyRow.KeyName, new Control[] { lblPropKeyName, txtPropKeyName } },
                { PropertyRow.Name, new Control[] { lblPropName, txtPropName } },
                { PropertyRow.Type, new Control[] { lblPropType, cboPropType } },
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
                cboPropType.SelectedIndex = -1;
                txtPropOptions.Clear();
                txtPropMin.Clear();
                txtPropMax.Clear();
                txtPropContent.Clear();
                cboPropContent.Items.Clear();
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
                cboPropType.SelectedItem = key.Kind.ToString();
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
        /// 布林值在 ini 註解上的寫法：<c>True</c>／<c>False</c>。
        /// </summary>
        private static string BoolText(bool value)
        {
            return value ? "True" : "False";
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
                cboPropContent.BeginUpdate();
                cboPropContent.Items.Clear();
                foreach (var option in key.Options) cboPropContent.Items.Add(option);
                cboPropContent.EndUpdate();
                cboPropContent.SelectedIndex = key.Options.IndexOf(key.Content);
                ShowContentEditor(cboPropContent);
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
            cboPropContent.Visible = editor == cboPropContent;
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
                    return new Control[] { txtPropContent, cboPropContent, chkPropContent };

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
                ttKeyInfo.SetToolTip(editor, error);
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
        /// 文字框一改就寫回 model 並重驗，解析不了的欄位立即變紅底，btnUpdate 也立即反映「內容變了」。
        /// <para>
        /// <b>不擋輸入、也不擋游標離開</b>。有些欄位的問題根本不在自己身上——把 Type 改成 Enum 之後
        /// Content 一定驗不過，要修好它得先去填 Options。所以只標紅、讓人自由移動；
        /// 真正的關卡是 Rendering／Update 的 <see cref="LogFieldErrors"/>，以及產碼前的 <see cref="ScriptValidator"/>。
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
            UpdateCommandState();
        }

        /// <summary>
        /// Type 下拉一選就換型別並重建屬性表。
        /// </summary>
        private void CboPropType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suspendEditorEvents) return;

            var key = SelectedKey();
            if (key == null) return;

            var kind = ParseKind(cboPropType.SelectedItem as string, key.Kind);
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
        private void CboPropContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_suspendEditorEvents) return;

            var key = SelectedKey();
            if (key == null || !(cboPropContent.SelectedItem is string selected)) return;

            key.Content = selected;
            RevalidateRows(key);
            UpdateCommandState();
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

            UpdateCommandState();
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

            if (_fieldErrors.TryGetValue(row, out string error)) Log("ERROR " + key.KeyName + ": " + error);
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

            UpdateCommandState();
        }

        /// <summary>
        /// Rendering 的本體。
        /// </summary>
        /// <param name="switchTab">
        /// 完成後是否切到 Preview 分頁。Analysis 自動觸發時為 <c>false</c>，避免打斷 Config 的檢視。
        /// </param>
        /// <returns>產出新的 Script 並畫好 Preview 時為 <c>true</c>；被任何一關擋下時為 <c>false</c>，Script 維持原樣。</returns>
        private bool RunRendering(bool switchTab)
        {
            Log("Rendering start");

            if (_model == null)
            {
                Log("ERROR no section; press Analysis first");
                return false;
            }

            if (LogFieldErrors())
            {
                Log("ERROR property fields have invalid values; fix them before rendering");
                return false;
            }

            var baseName = txtBaseName.Text.Trim();
            var ns = txtNamespace.Text.Trim();
            if (!NamingHelper.IsValidIdentifier(baseName))
            {
                Log("ERROR BaseName '" + baseName + "' is not a valid identifier");
                return false;
            }

            var script = ScriptBuilder.Build(_model, ns, baseName, Font);

            if (!ScriptValidator.Validate(script, out IList<string> errors))
            {
                foreach (var error in errors) Log("ERROR " + error);
                Log("Rendering aborted");
                return false;
            }

            SetScript(script);
            Log(string.Format("Script built: {0} fields, GroupBox {1}x{2}",
                script.Fields.Count, script.Layout.GroupBoxWidth, script.Layout.GroupBoxHeight));

            RenderPreview();
            if (switchTab) tbAnalysisResult.SelectedTab = tpPreview;
            Log("Rendering done");
            return true;
        }

        /// <summary>
        /// 依當下 Script 重畫 Preview 分頁。重畫前先清空，重按不會疊圖。
        /// </summary>
        private void RenderPreview()
        {
            pnlPreview.Controls.Clear();
            if (_script == null) return;
            pnlPreview.Controls.Add(CustomGroupBoxRenderer.Build(_script, ttKeyInfo));
        }

        /// <summary>
        /// 設定當下 Script，同步 Script 分頁的文字與按鈕狀態。
        /// </summary>
        private void SetScript(GenerationScript script)
        {
            _script = script;
            txtScript.Text = script == null ? string.Empty : ScriptSerializer.ToJson(script);
            txtScript.Select(0, 0);
            tsmiSaveScript.Enabled = script != null;
            UpdateCommandState();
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

            foreach (var error in _fieldErrors.Values) Log("ERROR " + key.KeyName + ": " + error);
            return true;
        }

        /// <summary>
        /// 套用 Config 分頁的修改：重跑 Rendering，成功後把 model 反寫成 ini 文字放回 <c>txtTextContent</c>，
        /// 並以此為新的比較基準（btnAnalysis／btnUpdate 隨之停用）。
        /// <para>
        /// 反寫的來源是 <see cref="_model"/> 而非 Script：這是 Analysis 的反向，
        /// 且候選值的逐項說明只存在 model 裡（Script 不帶它）。
        /// </para>
        /// <para>
        /// <b>先 Rendering、成功才寫回</b>：Rendering 被擋下時（紅格、BaseName 非法、Script 驗證不過），
        /// ini 文字與基準都不動，按鈕維持可用，修好再按一次即可。
        /// </para>
        /// </summary>
        private void BtnUpdateContent_Click(object sender, EventArgs e)
        {
            Log("Update start");

            if (_model == null)
            {
                Log("ERROR no section; press Analysis first");
                return;
            }

            if (LogFieldErrors())
            {
                Log("ERROR property fields have invalid values; fix them before updating");
                return;
            }

            if (!RunRendering(false))
            {
                Log("Update aborted");
                return;
            }

            txtTextContent.Text = IniWriter.Write(_model);
            txtTextContent.Select(0, 0);
            ResetChangeBaseline();
            _awaitingFirstUpdate = false;
            UpdateCommandState();
            Log(string.Format("Update done: {0} keys", _model.Keys.Count));
        }

        /// <summary>
        /// 把當下 Script 畫成一棵離線的控制項樹，放上剪貼簿供 Visual Studio 設計工具貼上。
        /// </summary>
        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (_script == null)
            {
                Log("ERROR no script; press Analysis or load a script first");
                return;
            }

            if (!ClipboardExporter.CopyToClipboard(_script, out string error))
            {
                Log("ERROR copy failed: " + error);
                return;
            }

            ttCopied.Show("已複製", btnCopy, 0, -28, 1500);
            Log("Copied " + _script.Layout.GroupBoxName + " to clipboard");
        }

        /// <summary>
        /// 只讀當下 Script 產出四個 .cs 檔。不讀屬性表、不讀 ini。
        /// 選資料夾前先用 <see cref="ConfirmExport"/> 列出會輸出哪些檔案。
        /// </summary>
        private void BtnExport_Click(object sender, EventArgs e)
        {
            Log("Export start (from script)");

            if (_script == null)
            {
                Log("ERROR no script; press Analysis or load a script first");
                return;
            }

            if (!ScriptValidator.Validate(_script, out IList<string> errors))
            {
                foreach (var error in errors) Log("ERROR " + error);
                Log("Export aborted");
                return;
            }

            if (!ConfirmExport(_script))
            {
                Log("Export cancelled");
                return;
            }

            using (var dialog = new FolderSelectDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    Log("Export cancelled");
                    return;
                }

                var files = new Dictionary<string, string>
                {
                    { CodeGenerator.ControlFileName(_script), CodeGenerator.GenerateControl(_script) },
                    { CodeGenerator.DesignerFileName(_script), CodeGenerator.GenerateDesigner(_script) },
                    { CodeGenerator.SettingFileName(_script), CodeGenerator.GenerateSetting(_script) },
                    { CodeGenerator.BinderFileName(_script), CodeGenerator.GenerateBinder(_script) }
                };

                if (!ConfirmOverwrite(dialog.DirectoryPath, files.Keys))
                {
                    Log("Export cancelled (overwrite declined)");
                    return;
                }

                foreach (var file in files)
                {
                    var path = Path.Combine(dialog.DirectoryPath, file.Key);
                    File.WriteAllText(path, file.Value, new UTF8Encoding(true));
                    Log("Wrote " + path);
                }
            }

            Log("Export done");
        }

        /// <summary>
        /// 選資料夾前先列出這次會輸出的四個檔案與各自的內容，讓使用者確認。
        /// </summary>
        /// <returns>按「確定」時為 <c>true</c>。</returns>
        private bool ConfirmExport(GenerationScript script)
        {
            var settingContent = new List<string>();
            var enumNames = script.Fields
                .Where(x => ScriptKind.Is(x.Kind, ScriptKind.Enum))
                .Select(x => x.EnumTypeName)
                .ToList();
            if (enumNames.Count > 0) settingContent.Add("enum " + string.Join(", ", enumNames));
            settingContent.Add(script.SettingClassName + "（POCO）");

            var lines = new[]
            {
                "將依目前的 Script 輸出以下 4 個檔案：",
                string.Empty,
                "• " + CodeGenerator.ControlFileName(script),
                "    UserControl " + script.ControlClassName + "（屬性與變更事件）",
                "• " + CodeGenerator.DesignerFileName(script),
                "    版面配置（InitializeComponent）",
                "• " + CodeGenerator.SettingFileName(script),
                "    " + string.Join("、", settingContent),
                "• " + CodeGenerator.BinderFileName(script),
                "    " + script.BinderClassName,
                string.Empty,
                "Namespace：" + script.Namespace,
                "欄位數：" + script.Fields.Count + FlagSummary(script),
                string.Empty,
                "按「確定」後選擇輸出資料夾。"
            };

            return MessageBox.Show(this, string.Join(Environment.NewLine, lines), "Export",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK;
        }

        /// <summary>
        /// 欄位數後面的補充說明，例「（隱藏 1、唯讀 2）」。全部可見且可修改時為空字串。
        /// 隱藏／唯讀的欄位照樣輸出，這裡只是提醒畫面上會少看到或改不了哪些。
        /// </summary>
        private static string FlagSummary(GenerationScript script)
        {
            var parts = new List<string>();
            var hidden = script.Fields.Count(x => !x.Visible);
            var readOnly = script.Fields.Count(x => x.ReadOnly);
            if (hidden > 0) parts.Add("隱藏 " + hidden);
            if (readOnly > 0) parts.Add("唯讀 " + readOnly);
            return parts.Count == 0 ? string.Empty : "（" + string.Join("、", parts) + "）";
        }

        /// <summary>
        /// 目錄下已有同名檔時列出並詢問是否覆寫。沒有同名檔則直接放行。
        /// </summary>
        private bool ConfirmOverwrite(string directory, IEnumerable<string> fileNames)
        {
            var existing = fileNames.Where(x => File.Exists(Path.Combine(directory, x))).ToList();
            if (existing.Count == 0) return true;

            var message = "以下檔案已存在，要覆寫嗎？" + Environment.NewLine + Environment.NewLine
                + string.Join(Environment.NewLine, existing);
            return MessageBox.Show(this, message, "Overwrite?",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        /// <summary>
        /// 從檔案載入 Script。驗證不過則保留原本的 Script。
        /// </summary>
        private void TsmiLoadScript_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = ScriptSerializer.FileFilter })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                var script = ScriptSerializer.Load(dialog.FileName, out string error);
                if (script == null)
                {
                    Log("ERROR load script failed: " + error);
                    return;
                }

                if (!ScriptValidator.Validate(script, out IList<string> errors))
                {
                    foreach (var item in errors) Log("ERROR " + item);
                    Log("Script rejected: " + dialog.FileName);
                    return;
                }

                SetScript(script);
                RenderPreview();
                Log(string.Format("Script loaded: {0} ({1} fields)", dialog.FileName, script.Fields.Count));
            }
        }

        /// <summary>
        /// 把當下 Script 存成檔案。
        /// </summary>
        private void TsmiSaveScript_Click(object sender, EventArgs e)
        {
            if (_script == null) return;

            using (var dialog = new SaveFileDialog
            {
                Filter = ScriptSerializer.FileFilter,
                FileName = _script.BaseName + ScriptSerializer.FileExtension
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    ScriptSerializer.Save(_script, dialog.FileName);
                    Log("Script saved: " + dialog.FileName);
                }
                catch (IOException ex)
                {
                    Log("ERROR save script failed: " + ex.Message);
                }
                catch (UnauthorizedAccessException ex)
                {
                    Log("ERROR save script failed: " + ex.Message);
                }
            }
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

        #endregion Analysis / Rendering / Generator
    }
}