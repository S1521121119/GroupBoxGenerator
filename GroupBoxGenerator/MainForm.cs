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
            _splitBarPosition = new Size((int)(splBody.Width * 0.64), (int)(splBody.Height * 0.64));
            Caption = "My Custom Template";
            Title = "DEMO";
            Version = Assembly.GetExecutingAssembly().GetName().Version;
            ReleaseDate = File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location);
            SubPanelStatus = SubPanelMode.Docked;
            SubPanelLayout = Orientation.Vertical;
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

        /// <summary>dgv 屬性表的列順序，與規格第 3 節一致。</summary>
        private enum PropertyRow
        {
            KeyName = 0,
            Type = 1,
            Options = 2,
            Min = 3,
            Max = 4,
            Content = 5,
            Comment = 6
        }

        /// <summary>置灰用的底色，代表該列對目前 Type 不適用。</summary>
        private static readonly Color DisabledBackColor = SystemColors.Control;

        /// <summary>驗證失敗的 cell 底色。</summary>
        private static readonly Color InvalidBackColor = Color.MistyRose;

        /// <summary>Analysis 的結果，餵 Config 分頁。</summary>
        private SectionModel _model;

        /// <summary>目前的 Script，Generator 的唯一輸入。</summary>
        private GenerationScript _script;

        /// <summary>切換 Key 時暫停 dgv 事件，避免填表過程觸發驗證。</summary>
        private bool _suspendGridEvents;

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
        /// 解析 <c>txtTextContent</c> 的 ini 文字，填滿 Config 分頁。不動 Script 與 Preview。
        /// </summary>
        private void BtnAnalysis_Click(object sender, EventArgs e)
        {
            Log("Analysis start");

            txtSectionName.Clear();
            txtSectionComment.Clear();
            lstKeyList.Items.Clear();
            dgvValueProperty.Rows.Clear();
            _model = null;

            IList<string> warnings;
            var model = IniAnalyzer.Parse(txtTextContent.Text, out warnings);
            foreach (var warning in warnings) Log(warning);

            if (model == null)
            {
                Log("Analysis aborted");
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
        }

        /// <summary>
        /// 切換選取的 Key 時，把該 Key 的七列屬性填進 dgv。
        /// </summary>
        private void LstKeyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            var key = SelectedKey();
            if (key == null)
            {
                dgvValueProperty.Rows.Clear();
                return;
            }

            _suspendGridEvents = true;
            try
            {
                dgvValueProperty.Rows.Clear();
                dgvValueProperty.Rows.Add("KeyName", key.KeyName);
                dgvValueProperty.Rows.Add("Type", key.Kind.ToString());
                dgvValueProperty.Rows.Add("Options", string.Join(",", key.Options));
                dgvValueProperty.Rows.Add("Min", key.Min.ToString(CultureInfo.InvariantCulture));
                dgvValueProperty.Rows.Add("Max", key.Max.ToString(CultureInfo.InvariantCulture));
                dgvValueProperty.Rows.Add("Content", key.Content);
                dgvValueProperty.Rows.Add("Comment", key.Comment);

                ValueCell(PropertyRow.KeyName).ReadOnly = true;
                ValueCell(PropertyRow.Comment).ReadOnly = true;

                ApplyTypeCell(key);
                ApplyContentCell(key);
                ApplyRowAvailability(key);
            }
            finally
            {
                _suspendGridEvents = false;
            }
        }

        /// <summary>
        /// 把 Type 那一列換成四選一的下拉。
        /// </summary>
        private void ApplyTypeCell(KeyModel key)
        {
            var cell = new DataGridViewComboBoxCell { FlatStyle = FlatStyle.Flat };
            cell.Items.AddRange(Enum.GetNames(typeof(ValueKind)));
            cell.Value = key.Kind.ToString();
            dgvValueProperty.Rows[(int)PropertyRow.Type].Cells[1] = cell;
        }

        /// <summary>
        /// 依 Type 決定 Content 那一列是下拉還是文字框。
        /// </summary>
        private void ApplyContentCell(KeyModel key)
        {
            var row = dgvValueProperty.Rows[(int)PropertyRow.Content];

            if (key.Kind == ValueKind.Enum)
            {
                var cell = new DataGridViewComboBoxCell { FlatStyle = FlatStyle.Flat };
                foreach (var option in key.Options) cell.Items.Add(option);
                cell.Value = key.Options.Contains(key.Content) ? key.Content : null;
                row.Cells[1] = cell;
            }
            else if (key.Kind == ValueKind.Bool)
            {
                var cell = new DataGridViewComboBoxCell { FlatStyle = FlatStyle.Flat };
                cell.Items.Add("True");
                cell.Items.Add("False");
                bool parsed;
                ScriptValidator.TryParseBool(key.Content, out parsed);
                cell.Value = parsed ? "True" : "False";
                row.Cells[1] = cell;
            }
            else
            {
                row.Cells[1] = new DataGridViewTextBoxCell { Value = key.Content };
            }
        }

        /// <summary>
        /// 依 Type 置灰不適用的列：Options 只給 Enum、Min/Max 只給 Int。
        /// </summary>
        private void ApplyRowAvailability(KeyModel key)
        {
            SetRowEnabled(PropertyRow.Options, key.Kind == ValueKind.Enum);
            SetRowEnabled(PropertyRow.Min, key.Kind == ValueKind.Int);
            SetRowEnabled(PropertyRow.Max, key.Kind == ValueKind.Int);
        }

        /// <summary>
        /// 設定單列可否編輯，並套上對應底色。
        /// </summary>
        private void SetRowEnabled(PropertyRow row, bool enabled)
        {
            var cell = ValueCell(row);
            cell.ReadOnly = !enabled;
            cell.Style.BackColor = enabled ? dgvValueProperty.DefaultCellStyle.BackColor : DisabledBackColor;
        }

        /// <summary>
        /// 取屬性表某一列的 Value 欄 cell。
        /// </summary>
        private DataGridViewCell ValueCell(PropertyRow row)
        {
            return dgvValueProperty.Rows[(int)row].Cells[1];
        }

        /// <summary>
        /// 取某一列 Value 欄的文字。
        /// </summary>
        private string ValueText(PropertyRow row)
        {
            var value = ValueCell(row).Value;
            return value == null ? string.Empty : value.ToString();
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
        /// 即時驗證編輯中的 cell。不合法就標紅、設 ErrorText 並寫 Log，同時擋下離開編輯。
        /// </summary>
        private void DgvValueProperty_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (_suspendGridEvents || e.ColumnIndex != 1) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgvValueProperty.Rows.Count) return;

            var key = SelectedKey();
            if (key == null) return;

            var text = e.FormattedValue == null ? string.Empty : e.FormattedValue.ToString();
            var error = ValidateCell((PropertyRow)e.RowIndex, text, key);
            var cell = dgvValueProperty.Rows[e.RowIndex].Cells[1];

            if (error == null)
            {
                cell.ErrorText = string.Empty;
                cell.Style.BackColor = cell.ReadOnly ? DisabledBackColor : dgvValueProperty.DefaultCellStyle.BackColor;
                return;
            }

            cell.ErrorText = error;
            cell.Style.BackColor = InvalidBackColor;
            Log("ERROR " + key.KeyName + ": " + error);
            e.Cancel = true;
        }

        /// <summary>
        /// 驗證單一 cell 的新值。合法時回傳 <c>null</c>，否則回傳錯誤訊息。
        /// </summary>
        private string ValidateCell(PropertyRow row, string text, KeyModel key)
        {
            var kind = row == PropertyRow.Type ? ParseKind(text, key.Kind) : key.Kind;

            switch (row)
            {
                case PropertyRow.Options:
                    if (kind == ValueKind.Enum && SplitOptions(text).Count == 0)
                        return "Type is Enum but Options is empty";
                    return null;

                case PropertyRow.Min:
                case PropertyRow.Max:
                    if (kind != ValueKind.Int) return null;
                    int bound;
                    if (!int.TryParse(text, out bound)) return "'" + text + "' is not a valid int";
                    var min = row == PropertyRow.Min ? bound : ParseIntOr(ValueText(PropertyRow.Min), int.MinValue);
                    var max = row == PropertyRow.Max ? bound : ParseIntOr(ValueText(PropertyRow.Max), int.MaxValue);
                    if (min > max) return "Min " + min + " is greater than Max " + max;
                    return null;

                case PropertyRow.Content:
                    return ValidateContent(kind, text);

                case PropertyRow.Type:
                    if (!Enum.GetNames(typeof(ValueKind)).Contains(text))
                        return "'" + text + "' is not one of Text/Int/Bool/Enum";
                    return null;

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
                    int content;
                    if (!int.TryParse(text, out content)) return "Content '" + text + "' is not a valid int";
                    var min = ParseIntOr(ValueText(PropertyRow.Min), int.MinValue);
                    var max = ParseIntOr(ValueText(PropertyRow.Max), int.MaxValue);
                    if (content < min || content > max)
                        return "Content " + content + " is outside [" + min + ", " + max + "]";
                    return null;

                case ValueKind.Bool:
                    bool parsed;
                    if (!ScriptValidator.TryParseBool(text, out parsed))
                        return "Content '" + text + "' is not a valid bool";
                    return null;

                default:
                    return null;
            }
        }

        /// <summary>
        /// 編輯完成後把值寫回 <see cref="_model"/>；改 Type 時整列重建。
        /// </summary>
        private void DgvValueProperty_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_suspendGridEvents || e.ColumnIndex != 1) return;

            var key = SelectedKey();
            if (key == null) return;

            switch ((PropertyRow)e.RowIndex)
            {
                case PropertyRow.Type:
                    key.Kind = ParseKind(ValueText(PropertyRow.Type), key.Kind);
                    _suspendGridEvents = true;
                    try
                    {
                        ApplyContentCell(key);
                        ApplyRowAvailability(key);
                    }
                    finally
                    {
                        _suspendGridEvents = false;
                    }
                    break;

                case PropertyRow.Options:
                    key.Options = SplitOptions(ValueText(PropertyRow.Options));
                    break;

                case PropertyRow.Min:
                    key.Min = ParseIntOr(ValueText(PropertyRow.Min), int.MinValue);
                    break;

                case PropertyRow.Max:
                    key.Max = ParseIntOr(ValueText(PropertyRow.Max), int.MaxValue);
                    break;

                case PropertyRow.Content:
                    key.Content = ValueText(PropertyRow.Content);
                    break;
            }
        }

        /// <summary>
        /// 產生 Script，再依 Script 畫出 Preview。
        /// </summary>
        private void BtnRendering_Click(object sender, EventArgs e)
        {
            Log("Rendering start");

            if (_model == null)
            {
                Log("ERROR no section; press Analysis first");
                return;
            }

            if (HasInvalidCell())
            {
                Log("ERROR grid has invalid cells; fix them before rendering");
                return;
            }

            var baseName = txtBaseName.Text.Trim();
            var ns = txtNamespace.Text.Trim();
            if (!NamingHelper.IsValidIdentifier(baseName))
            {
                Log("ERROR BaseName '" + baseName + "' is not a valid identifier");
                return;
            }

            var script = ScriptBuilder.Build(_model, ns, baseName, Font);

            IList<string> errors;
            if (!ScriptValidator.Validate(script, out errors))
            {
                foreach (var error in errors) Log("ERROR " + error);
                Log("Rendering aborted");
                return;
            }

            SetScript(script);
            Log(string.Format("Script built: {0} fields, GroupBox {1}x{2}",
                script.Fields.Count, script.Layout.GroupBoxWidth, script.Layout.GroupBoxHeight));

            RenderPreview();
            tbAnalysisResult.SelectedTab = tpPreview;
            Log("Rendering done");
        }

        /// <summary>
        /// 依當下 Script 重畫 Preview 分頁。重畫前先清空，重按不會疊圖。
        /// </summary>
        private void RenderPreview()
        {
            tpPreview.Controls.Clear();
            if (_script == null) return;
            tpPreview.Controls.Add(GroupBoxRenderer.Build(_script, ttKeyInfo));
        }

        /// <summary>
        /// 設定當下 Script，同步 Script 分頁的文字與 Save 按鈕狀態。
        /// </summary>
        private void SetScript(GenerationScript script)
        {
            _script = script;
            txtScript.Text = script == null ? string.Empty : ScriptSerializer.ToJson(script);
            txtScript.Select(0, 0);
            btnSaveScript.Enabled = script != null;
        }

        /// <summary>
        /// 檢查屬性表是否還有標紅的 cell。
        /// </summary>
        private bool HasInvalidCell()
        {
            foreach (DataGridViewRow row in dgvValueProperty.Rows)
            {
                if (!string.IsNullOrEmpty(row.Cells[1].ErrorText)) return true;
            }
            return false;
        }

        /// <summary>
        /// 只讀當下 Script 產出三個 .cs 檔。不讀 dgv、不讀 ini。
        /// </summary>
        private void BtnGenerator_Click(object sender, EventArgs e)
        {
            Log("Generator start (from script)");

            if (_script == null)
            {
                Log("ERROR no script; press Rendering or load a script first");
                return;
            }

            IList<string> errors;
            if (!ScriptValidator.Validate(_script, out errors))
            {
                foreach (var error in errors) Log("ERROR " + error);
                Log("Generator aborted");
                return;
            }

            using (var dialog = new FolderBrowserDialog { Description = "選擇產出目錄" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    Log("Generator cancelled");
                    return;
                }

                var files = new Dictionary<string, string>
                {
                    { CodeGenerator.ControlFileName(_script), CodeGenerator.GenerateControl(_script) },
                    { CodeGenerator.DesignerFileName(_script), CodeGenerator.GenerateDesigner(_script) },
                    { CodeGenerator.PresenterFileName(_script), CodeGenerator.GeneratePresenter(_script) }
                };

                if (!ConfirmOverwrite(dialog.SelectedPath, files.Keys))
                {
                    Log("Generator cancelled (overwrite declined)");
                    return;
                }

                foreach (var file in files)
                {
                    var path = Path.Combine(dialog.SelectedPath, file.Key);
                    File.WriteAllText(path, file.Value, new UTF8Encoding(true));
                    Log("Wrote " + path);
                }
            }

            Log("Generator done");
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
        private void BtnLoadScript_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = ScriptSerializer.FileFilter })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                string error;
                var script = ScriptSerializer.Load(dialog.FileName, out error);
                if (script == null)
                {
                    Log("ERROR load script failed: " + error);
                    return;
                }

                IList<string> errors;
                if (!ScriptValidator.Validate(script, out errors))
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
        private void BtnSaveScript_Click(object sender, EventArgs e)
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
            ValueKind kind;
            return Enum.TryParse(text, true, out kind) ? kind : fallback;
        }

        /// <summary>
        /// 解析整數，失敗時退回指定值。
        /// </summary>
        private static int ParseIntOr(string text, int fallback)
        {
            int value;
            return int.TryParse(text, out value) ? value : fallback;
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