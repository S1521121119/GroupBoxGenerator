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

        /// <summary>dgv 屬性表的列順序，與 ini 註解結構的區塊順序一致。</summary>
        private enum PropertyRow
        {
            KeyName = 0,
            Name = 1,
            Type = 2,
            Options = 3,
            Min = 4,
            Max = 5,
            Content = 6,
            Description = 7
        }

        /// <summary>唯讀 cell 的底色。</summary>
        private static readonly Color ReadOnlyBackColor = SystemColors.Control;

        /// <summary>驗證失敗的 cell 底色。</summary>
        private static readonly Color InvalidBackColor = Color.MistyRose;

        /// <summary>Analysis 的結果，餵 Config 分頁，也是 ToPlain 的來源。</summary>
        private SectionModel _model;

        /// <summary>目前的 Script，Generator 與 Copy 的唯一輸入。</summary>
        private GenerationScript _script;

        /// <summary>切換 Key 時暫停 dgv 事件，避免填表過程觸發驗證。</summary>
        private bool _suspendGridEvents;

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
        /// <item><c>btnUpdate</c>：Config 分頁的內容與基準不同才啟用，見 <see cref="HasPendingChanges"/>。</item>
        /// </list>
        /// </summary>
        private void UpdateCommandState()
        {
            tbAnalysisResult.Enabled = _model != null || _script != null;
            btnAnalysis.Enabled = !string.Equals(txtTextContent.Text, _analyzedText, StringComparison.Ordinal);
            btnUpdate.Enabled = HasPendingChanges();
        }

        /// <summary>
        /// Config 分頁是否有尚未 Update 的修改：model 反寫的 ini 文字、Namespace、BaseName 任一與基準不同。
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
            RunRendering(false);
            UpdateCommandState();
        }

        /// <summary>
        /// 切換選取的 Key 時，把該 Key 的八列屬性填進 dgv。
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
                dgvValueProperty.Rows.Add("Name", key.Name);
                dgvValueProperty.Rows.Add("Type", key.Kind.ToString());
                dgvValueProperty.Rows.Add("Options", string.Join(",", key.Options));
                dgvValueProperty.Rows.Add("Min", KindRules.FormatBound(key.Min));
                dgvValueProperty.Rows.Add("Max", KindRules.FormatBound(key.Max));
                dgvValueProperty.Rows.Add("Content", key.Content);
                dgvValueProperty.Rows.Add("Description", key.Description);

                var keyNameCell = ValueCell(PropertyRow.KeyName);
                keyNameCell.ReadOnly = true;
                keyNameCell.Style.BackColor = ReadOnlyBackColor;

                WithParkedCurrentCell(() =>
                {
                    ApplyTypeCell(key);
                    ApplyContentCell(key);
                    ApplyRowVisibility(key);
                });
            }
            finally
            {
                _suspendGridEvents = false;
            }
        }

        /// <summary>
        /// 把 Type 那一列換成型別下拉。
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
        /// <para>
        /// <b>Enum 但還沒填 Options 時走文字框</b>，不是空下拉。把 Type 從 Text 改成 Enum 的當下
        /// 一定還沒有候選值，這時給一個空的 ComboBox cell 等於把人關進死路：
        /// 下拉選不到東西、原本的值也被清掉，而 Content 又永遠驗不過。
        /// 文字框至少留著原值，等 Options 填好再換成下拉。
        /// </para>
        /// </summary>
        private void ApplyContentCell(KeyModel key)
        {
            var row = dgvValueProperty.Rows[(int)PropertyRow.Content];

            if (key.Kind == ValueKind.Enum && key.Options.Count > 0)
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
        /// 依 Type 隱藏用不到的列：Options 只給 Enum、Min/Max 只給數值型別。
        /// <para>
        /// 適用性判斷一律問 <see cref="KindRules"/>，與 ToPlain 的區塊取捨共用同一套規則。
        /// 呼叫端必須包在 <see cref="WithParkedCurrentCell"/> 裡：隱藏目前 cell 所在的列會擲例外。
        /// </para>
        /// </summary>
        private void ApplyRowVisibility(KeyModel key)
        {
            SetRowVisible(PropertyRow.Options, KindRules.UsesOptions(key.Kind));
            SetRowVisible(PropertyRow.Min, KindRules.UsesRange(key.Kind));
            SetRowVisible(PropertyRow.Max, KindRules.UsesRange(key.Kind));
        }

        /// <summary>
        /// 先把游標停到永遠可見的 KeyName 標頭格，執行 <paramref name="action"/>，再把游標放回原位
        /// （原位所在的列已被隱藏時就留在標頭格）。
        /// <para>
        /// 換掉 cell 物件、隱藏列，都不能碰到目前 cell，否則 DataGridView 會擲例外。
        /// 這一步<b>不能在 <c>CellEndEdit</c>／<c>CellValueChanged</c> 裡直接做</b>：
        /// 那時改 <c>CurrentCell</c> 會變成 <c>SetCurrentCellAddressCore</c> 的重入呼叫而擲例外。
        /// 先前用 catch 把例外吞掉，結果列的顯示／隱藏整段沒有生效，畫面停在舊型別上；
        /// 所以從編輯事件觸發的重建一律用 <c>BeginInvoke</c> 延到事件結束後（見 <see cref="QueueRefreshRows"/>）。
        /// </para>
        /// </summary>
        private void WithParkedCurrentCell(Action action)
        {
            var current = dgvValueProperty.CurrentCell;
            var rowIndex = current == null ? -1 : current.RowIndex;
            var columnIndex = current == null ? -1 : current.ColumnIndex;

            dgvValueProperty.EndEdit();
            dgvValueProperty.CurrentCell = dgvValueProperty.Rows[(int)PropertyRow.KeyName].Cells[0];

            action();

            if (rowIndex >= 0 && rowIndex < dgvValueProperty.Rows.Count && dgvValueProperty.Rows[rowIndex].Visible)
            {
                dgvValueProperty.CurrentCell = dgvValueProperty.Rows[rowIndex].Cells[columnIndex];
            }
        }

        /// <summary>
        /// 設定單列是否顯示。隱藏時順手清掉錯誤標記，免得看不見的紅格擋住 Rendering。
        /// </summary>
        private void SetRowVisible(PropertyRow row, bool visible)
        {
            dgvValueProperty.Rows[(int)row].Visible = visible;
            if (visible) return;

            var cell = ValueCell(row);
            cell.ErrorText = string.Empty;
            cell.Style.BackColor = dgvValueProperty.DefaultCellStyle.BackColor;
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
        /// 即時驗證編輯中的 cell。不合法就標紅、設 ErrorText 並寫 Log。
        /// <para>
        /// <b>刻意不設 <c>e.Cancel</c></b>。擋下離開編輯看似嚴謹，實際上會把人鎖死：
        /// 有些格子的問題根本不在自己身上——把 Type 改成 Enum 之後 Content 一定驗不過，
        /// 而要修好它得先去填 Options，偏偏 <c>Cancel</c> 讓游標離不開 Content。
        /// 改成只標紅、讓人自由移動；真正的關卡是 Rendering／ToPlain 的
        /// <see cref="HasInvalidCell"/>，以及產碼前的 <see cref="ScriptValidator"/>。
        /// </para>
        /// </summary>
        private void DgvValueProperty_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (_suspendGridEvents || e.ColumnIndex != 1) return;
            if (e.RowIndex < 0 || e.RowIndex >= dgvValueProperty.Rows.Count) return;

            var key = SelectedKey();
            if (key == null) return;

            var text = e.FormattedValue == null ? string.Empty : e.FormattedValue.ToString();
            var error = ValidateCell((PropertyRow)e.RowIndex, text, key);

            MarkCell((PropertyRow)e.RowIndex, error);
            if (error != null) Log("ERROR " + key.KeyName + ": " + error);
        }

        /// <summary>
        /// 依驗證結果更新單一 cell 的紅底與 ErrorText。
        /// </summary>
        /// <param name="row">要標記的列。</param>
        /// <param name="error">錯誤訊息；<c>null</c> 代表合法，會清掉既有標記。</param>
        private void MarkCell(PropertyRow row, string error)
        {
            var cell = ValueCell(row);

            if (error == null)
            {
                cell.ErrorText = string.Empty;
                cell.Style.BackColor = cell.ReadOnly ? ReadOnlyBackColor : dgvValueProperty.DefaultCellStyle.BackColor;
                return;
            }

            cell.ErrorText = error;
            cell.Style.BackColor = InvalidBackColor;
        }

        /// <summary>
        /// 重驗目前顯示中的所有可疑列。
        /// <para>
        /// 這些欄位彼此牽連——改 Type 會讓 Content 失效、填好 Options 又會讓它復活、
        /// 改 Min 可能把 Content 擠出範圍。只驗剛編輯完的那一格，紅底就會停在過期的狀態。
        /// </para>
        /// </summary>
        private void RevalidateRows(KeyModel key)
        {
            var rows = new[] { PropertyRow.Options, PropertyRow.Min, PropertyRow.Max, PropertyRow.Content };

            foreach (var row in rows)
            {
                if (!dgvValueProperty.Rows[(int)row].Visible) continue;
                MarkCell(row, ValidateCell(row, ValueText(row), key));
            }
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
                    if (KindRules.UsesOptions(kind) && SplitOptions(text).Count == 0)
                        return "Type is Enum but Options is empty";
                    return null;

                case PropertyRow.Min:
                case PropertyRow.Max:
                    if (!KindRules.UsesRange(kind)) return null;
                    double bound;
                    if (!KindRules.TryParseBound(text, out bound))
                        return "'" + text + "' is not a valid number (use -Inf / Inf for unbounded)";
                    var min = row == PropertyRow.Min ? bound : BoundOr(PropertyRow.Min, KindRules.DefaultMin(kind));
                    var max = row == PropertyRow.Max ? bound : BoundOr(PropertyRow.Max, KindRules.DefaultMax(kind));
                    if (min > max)
                        return "Min " + KindRules.FormatBound(min) + " is greater than Max " + KindRules.FormatBound(max);
                    return null;

                case PropertyRow.Content:
                    return ValidateContent(kind, text);

                case PropertyRow.Type:
                    if (!Enum.GetNames(typeof(ValueKind)).Contains(text))
                        return "'" + text + "' is not one of Text/Int/Double/Bool/Enum";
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
                    bool parsed;
                    if (!ScriptValidator.TryParseBool(text, out parsed))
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
        /// 下拉 cell（Type、Enum／Bool 的 Content）一選就提交，不必等游標離開那一格。
        /// <para>
        /// DataGridView 預設要離開 cell 才提交值。對 Type 來說，這代表選完新型別後畫面毫無反應，
        /// 看起來就像表格沒有跟著改。提交後會觸發 <see cref="DgvValueProperty_CellValueChanged"/>。
        /// </para>
        /// </summary>
        private void DgvValueProperty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (_suspendGridEvents) return;
            if (dgvValueProperty.IsCurrentCellDirty && dgvValueProperty.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvValueProperty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        /// <summary>
        /// 下拉 cell 的值一提交就寫回 model：Type 換型別並重建整張表，Content 直接寫回。
        /// <para>
        /// 放在這裡而不是 <c>CellEndEdit</c>：下拉一提交就會走到這裡，不用等離開 cell，
        /// btnUpdate 也能立刻反映「內容變了」。
        /// 重建本身用 <see cref="QueueRefreshRows"/> 延後執行，理由見 <see cref="WithParkedCurrentCell"/>。
        /// </para>
        /// </summary>
        private void DgvValueProperty_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_suspendGridEvents || e.ColumnIndex != 1) return;

            var key = SelectedKey();
            if (key == null) return;

            switch ((PropertyRow)e.RowIndex)
            {
                case PropertyRow.Type:
                    var kind = ParseKind(ValueText(PropertyRow.Type), key.Kind);
                    if (kind == key.Kind) return;

                    key.Kind = kind;
                    // 換型別等於換一組邊界慣例（Int 用 int 極值、Double 用 ±Inf），舊值留著只會誤導。
                    key.Min = KindRules.DefaultMin(key.Kind);
                    key.Max = KindRules.DefaultMax(key.Kind);
                    QueueRefreshRows(key, true);
                    break;

                case PropertyRow.Content:
                    key.Content = ValueText(PropertyRow.Content);
                    break;

                default:
                    return;
            }

            UpdateCommandState();
        }

        /// <summary>
        /// 編輯完成後把值寫回 <see cref="_model"/>。Type 由 <see cref="DgvValueProperty_CellValueChanged"/> 處理。
        /// </summary>
        private void DgvValueProperty_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_suspendGridEvents || e.ColumnIndex != 1) return;

            var key = SelectedKey();
            if (key == null) return;

            switch ((PropertyRow)e.RowIndex)
            {
                case PropertyRow.Name:
                    key.Name = ValueText(PropertyRow.Name);
                    break;

                case PropertyRow.Options:
                    key.Options = SplitOptions(ValueText(PropertyRow.Options));
                    // Content 那一格的候選來源就是這裡，改完必須重建，否則下拉會停在舊清單。
                    QueueRefreshRows(key, false);
                    break;

                case PropertyRow.Min:
                    key.Min = BoundOr(PropertyRow.Min, KindRules.DefaultMin(key.Kind));
                    RevalidateRows(key);
                    break;

                case PropertyRow.Max:
                    key.Max = BoundOr(PropertyRow.Max, KindRules.DefaultMax(key.Kind));
                    RevalidateRows(key);
                    break;

                case PropertyRow.Content:
                    key.Content = ValueText(PropertyRow.Content);
                    break;

                case PropertyRow.Description:
                    key.Description = ValueText(PropertyRow.Description);
                    break;
            }

            UpdateCommandState();
        }

        /// <summary>
        /// 把 <see cref="RefreshRows"/> 排到目前的 dgv 事件結束之後才執行。
        /// </summary>
        private void QueueRefreshRows(KeyModel key, bool typeChanged)
        {
            BeginInvoke(new Action(() => RefreshRows(key, typeChanged)));
        }

        /// <summary>
        /// 重建 Content 那一格、套用列可見性，最後重驗。填表期間關掉事件避免遞迴。
        /// </summary>
        /// <param name="key">排程當下選取的 Key。執行時已換成別的 Key 就不做事。</param>
        /// <param name="typeChanged">
        /// 是否剛換過型別。是的話把 Min/Max 兩格同步成 <paramref name="key"/> 的新值，
        /// Bool 的 Content 也同步回 model（下拉只有 True/False，畫面與 model 不能各說各話）。
        /// </param>
        private void RefreshRows(KeyModel key, bool typeChanged)
        {
            if (key != SelectedKey()) return;

            _suspendGridEvents = true;
            try
            {
                WithParkedCurrentCell(() =>
                {
                    if (typeChanged)
                    {
                        ValueCell(PropertyRow.Min).Value = KindRules.FormatBound(key.Min);
                        ValueCell(PropertyRow.Max).Value = KindRules.FormatBound(key.Max);
                    }

                    ApplyContentCell(key);
                    if (typeChanged && key.Kind == ValueKind.Bool) key.Content = ValueText(PropertyRow.Content);

                    ApplyRowVisibility(key);
                    RevalidateRows(key);
                });
            }
            finally
            {
                _suspendGridEvents = false;
            }

            // 換成 Bool 時 Content 會被同步成 True/False，model 又變了一次。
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

            if (HasInvalidCell())
            {
                Log("ERROR grid has invalid cells; fix them before rendering");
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

            IList<string> errors;
            if (!ScriptValidator.Validate(script, out errors))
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
            pnlPreview.Controls.Add(GroupBoxRenderer.Build(_script, ttKeyInfo));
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
        /// 檢查屬性表是否還有標紅的 cell。隱藏的列不算，那些欄位對目前 Type 沒有意義。
        /// </summary>
        private bool HasInvalidCell()
        {
            foreach (DataGridViewRow row in dgvValueProperty.Rows)
            {
                if (!row.Visible) continue;
                if (!string.IsNullOrEmpty(row.Cells[1].ErrorText)) return true;
            }
            return false;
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

            if (HasInvalidCell())
            {
                Log("ERROR grid has invalid cells; fix them before updating");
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

            string error;
            if (!ClipboardExporter.CopyToClipboard(_script, out error))
            {
                Log("ERROR copy failed: " + error);
                return;
            }

            ttCopied.Show("已複製", btnCopy, 0, -28, 1500);
            Log("Copied " + _script.Layout.GroupBoxName + " to clipboard");
        }

        /// <summary>
        /// 只讀當下 Script 產出三個 .cs 檔。不讀 dgv、不讀 ini。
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

            IList<string> errors;
            if (!ScriptValidator.Validate(_script, out errors))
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
                    { CodeGenerator.PresenterFileName(_script), CodeGenerator.GeneratePresenter(_script) }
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
        /// 選資料夾前先列出這次會輸出的三個檔案與各自的內容，讓使用者確認。
        /// </summary>
        /// <returns>按「確定」時為 <c>true</c>。</returns>
        private bool ConfirmExport(GenerationScript script)
        {
            var presenterContent = new List<string>();
            var enumNames = script.Fields
                .Where(x => ScriptKind.Is(x.Kind, ScriptKind.Enum))
                .Select(x => x.EnumTypeName)
                .ToList();
            if (enumNames.Count > 0) presenterContent.Add("enum " + string.Join(", ", enumNames));
            presenterContent.Add(script.SettingClassName + "（POCO）");
            presenterContent.Add(script.PresenterClassName);

            var lines = new[]
            {
                "將依目前的 Script 輸出以下 3 個檔案：",
                string.Empty,
                "• " + CodeGenerator.ControlFileName(script),
                "    UserControl " + script.ControlClassName + "（Update/Get 方法）",
                "• " + CodeGenerator.DesignerFileName(script),
                "    版面配置（InitializeComponent）",
                "• " + CodeGenerator.PresenterFileName(script),
                "    " + string.Join("、", presenterContent),
                string.Empty,
                "Namespace：" + script.Namespace,
                "欄位數：" + script.Fields.Count,
                string.Empty,
                "按「確定」後選擇輸出資料夾。"
            };

            return MessageBox.Show(this, string.Join(Environment.NewLine, lines), "Export",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.OK;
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
            ValueKind kind;
            return Enum.TryParse(text, true, out kind) ? kind : fallback;
        }

        /// <summary>
        /// 讀某一列的邊界值，讀不出來時退回指定值。
        /// </summary>
        private double BoundOr(PropertyRow row, double fallback)
        {
            double value;
            return KindRules.TryParseBound(ValueText(row), out value) ? value : fallback;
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