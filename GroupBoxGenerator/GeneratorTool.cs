using GroupBoxGenerator.Controls;
using GroupBoxGenerator.Ini;
using GroupBoxGenerator.Models;
using GroupBoxGenerator.Output;
using GroupBoxGenerator.Scripting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace GroupBoxGenerator
{
    public partial class GeneratorTool : Form
    {
        public GeneratorTool()
        {
            InitializeComponent();
            InitializeTextBox();

            InitializeSubPanel();
            Caption = "Generator Tool";
            Title = "Generator";
            Version = Assembly.GetExecutingAssembly().GetName().Version;
            ReleaseDate = File.GetLastWriteTime(Assembly.GetExecutingAssembly().Location);
        }

        #region Framework

        public enum SubPanelMode
        {
            Hidden,
            Docked,
            Floating
        }

        public enum PanelPosition
        {
            Right,
            Bottom
        }

        // 浮動窗；不為 null 表示 tlpInformation 目前在浮動窗內
        private Form _floatingForm;

        private SubPanelMode _subPanelMode = SubPanelMode.Docked;
        private PanelPosition _panelPosition = PanelPosition.Right;

        // Right / Bottom 各自的分隔線比例（SplitterDistance ÷ splBody 寬或高），切換位置時各自記住
        private double _rightSplitterRatio = 0.64;

        private double _bottomSplitterRatio = 0.64;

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

        public PanelPosition SubPanelPosition
        {
            get => _panelPosition;
            set => ApplyPosition(value);
        }

        public SubPanelMode SubPanelStatus
        {
            get => _subPanelMode;
            set => ApplyPanelMode(value);
        }

        // 目前位置的分隔線比例
        private double SplitterRatio
        {
            get => _panelPosition == PanelPosition.Right ? _rightSplitterRatio : _bottomSplitterRatio;
            set
            {
                if (_panelPosition == PanelPosition.Right)
                    _rightSplitterRatio = value;
                else
                    _bottomSplitterRatio = value;
            }
        }

        // 在建構子的 InitializeComponent() 之後呼叫。初始位置與分隔線比例以 Designer 的 splBody 為準
        // （Orientation：Vertical → Right、Horizontal → Bottom）
        private void InitializeTextBox()
        {
            var sb = new StringBuilder();
            sb.AppendLine("[Demo]");
            sb.AppendLine("Key A = 1");
            sb.AppendLine("Key B = 2.2");
            sb.AppendLine("Key C = True");
            sb.AppendLine("Key D = Test");
            sb.AppendLine(";{A|B|C|D|E}");
            sb.AppendLine("Key E = E");

            rtxRawData.Text = sb.ToString();
            _savedText = rtxRawData.Text;
        }

        private void InitializeSubPanel()
        {
            _panelPosition = splBody.Orientation == Orientation.Vertical ? PanelPosition.Right : PanelPosition.Bottom;
            SaveSplitterRatio();
            RefreshSubPanelUi();
        }

        // 依目前模式與位置同步 Panel2 收合、選單打勾與 Panel Position 選單啟用狀態
        private void RefreshSubPanelUi()
        {
            splBody.Panel2Collapsed = _subPanelMode != SubPanelMode.Docked;
            tsmiDockPanel.Checked = _subPanelMode == SubPanelMode.Docked;
            tsmiFloatPanel.Checked = _subPanelMode == SubPanelMode.Floating;
            tsmiPanelPosition.Enabled = _subPanelMode == SubPanelMode.Docked;
            tsmiPositionRight.Checked = _panelPosition == PanelPosition.Right;
            tsmiPositionBottom.Checked = _panelPosition == PanelPosition.Bottom;
        }

        private int GetSplitLength()
        {
            var length = splBody.Orientation == Orientation.Vertical ? splBody.Width : splBody.Height;
            return Math.Max(1, length);
        }

        // 記住目前位置的分隔線比例（僅在 Docked 時呼叫才有意義）
        private void SaveSplitterRatio()
        {
            if (GetSplitLength() <= splBody.SplitterWidth) return; // 例如視窗最小化
            SplitterRatio = (double)splBody.SplitterDistance / GetSplitLength();
        }

        // 套用目前位置記住的分隔線比例
        private void ApplySplitterRatio()
        {
            var length = GetSplitLength();
            var min = splBody.Panel1MinSize;
            var max = length - splBody.Panel2MinSize - splBody.SplitterWidth;
            if (max < min) return;

            var distance = (int)Math.Round(length * SplitterRatio);
            splBody.SplitterDistance = Math.Min(max, Math.Max(min, distance));
        }

        // 計算 Panel2 在 Docked 時的螢幕位置與尺寸（Panel2 收合時依 SplitterDistance 推算）
        private Rectangle GetDockedPanelScreenBounds()
        {
            var offset = splBody.SplitterDistance + splBody.SplitterWidth;
            var bounds = splBody.Orientation == Orientation.Vertical
                ? new Rectangle(offset, 0, splBody.Width - offset, splBody.Height)
                : new Rectangle(0, offset, splBody.Width, splBody.Height - offset);
            return splBody.RectangleToScreen(bounds);
        }

        // 把 tlpInformation（按鈕列與 pnlInformation）放回 splBody.Panel2
        private void ReturnInformationPanel()
        {
            if (tlpInformation.Parent == splBody.Panel2) return;
            tlpInformation.Parent?.Controls.Remove(tlpInformation);
            splBody.Panel2.Controls.Add(tlpInformation);
        }

        private void SetFloatingPanel(bool floating)
        {
            if (floating == (_floatingForm != null)) return;

            if (floating)
            {
                // 建立浮動窗，client 區對齊 Docked 時 Panel2 的位置與尺寸，再把 Panel 移進去
                var dockedBounds = GetDockedPanelScreenBounds();
                _floatingForm = new Form
                {
                    Text = "Panel",
                    StartPosition = FormStartPosition.Manual,
                    ClientSize = dockedBounds.Size,
                };
                var borderWidth = (_floatingForm.Width - _floatingForm.ClientSize.Width) / 2;
                var titleHeight = _floatingForm.Height - _floatingForm.ClientSize.Height - borderWidth;
                _floatingForm.Location = new Point(dockedBounds.X - borderWidth, dockedBounds.Y - titleHeight);

                tlpInformation.Parent?.Controls.Remove(tlpInformation);
                _floatingForm.Controls.Add(tlpInformation);

                _floatingForm.FormClosing += FloatingForm_FormClosing;
                _floatingForm.Show(this);
            }
            else
            {
                // 程式關閉浮動窗：先解除事件，避免觸發「使用者關窗 → Hidden」；
                // 先把 Panel 收回 Panel2，避免隨浮動窗一起 Dispose
                _floatingForm.FormClosing -= FloatingForm_FormClosing;
                ReturnInformationPanel();
                _floatingForm.Close();
                _floatingForm = null;
            }
        }

        // 使用者自行關閉浮動窗 → Panel 收回並切換為 Hidden；主視窗關閉連帶關閉時不變更狀態
        private void FloatingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.FormOwnerClosing) return;

            _floatingForm.FormClosing -= FloatingForm_FormClosing;
            ReturnInformationPanel();
            _floatingForm = null;

            SubPanelStatus = SubPanelMode.Hidden;
        }

        private void ApplyPosition(PanelPosition position)
        {
            if (position == _panelPosition) return;

            var docked = _subPanelMode == SubPanelMode.Docked;
            if (docked) SaveSplitterRatio();

            _panelPosition = position;
            // Right：左右並排（splitter 垂直）；Bottom：上下疊放（splitter 水平）
            splBody.Orientation = position == PanelPosition.Right ? Orientation.Vertical : Orientation.Horizontal;
            RefreshSubPanelUi();

            if (docked) ApplySplitterRatio();
        }

        private void ApplyPanelMode(SubPanelMode mode)
        {
            if (_subPanelMode == mode) return;

            if (_subPanelMode == SubPanelMode.Docked) SaveSplitterRatio();
            _subPanelMode = mode;

            SetFloatingPanel(mode == SubPanelMode.Floating);
            RefreshSubPanelUi();

            if (mode == SubPanelMode.Docked) ApplySplitterRatio();
        }

        private void TsmiPanelPosition_Click(object sender, EventArgs e)
        {
            SubPanelPosition = sender == tsmiPositionBottom ? PanelPosition.Bottom : PanelPosition.Right;
        }

        private void TsmiPanelMode_Click(object sender, EventArgs e)
        {
            var clicked = sender == tsmiFloatPanel ? SubPanelMode.Floating : SubPanelMode.Docked;

            // 再點一次已打勾的項目 → Hidden；否則切換到該模式
            SubPanelStatus = SubPanelStatus == clicked ? SubPanelMode.Hidden : clicked;
        }

        #endregion Framework

        #region Sections

        private const string DefaultNamespace = "CustomSetting";

        private string _namespace = DefaultNamespace;

        /// <summary>全部 Section 共用的 Namespace。</summary>
        public string Namespace
        {
            get => _namespace;
            set
            {
                if (string.Equals(_namespace, value, StringComparison.Ordinal)) return;
                _namespace = value;
                Log("Namespace: " + value);
                foreach (var preview in Previews()) preview.Namespace = value;
            }
        }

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

        private IList<SectionPreview> Previews()
        {
            return pnlInformation.Controls.OfType<SectionPreview>().ToList();
        }

        private void ClearPreviews()
        {
            pnlInformation.AutoScrollPosition = Point.Empty;
            foreach (var preview in Previews()) preview.Dispose();
            UpdateCommandState();
        }

        // 有預覽才能 Update／Copy All／Export All
        private void UpdateCommandState()
        {
            var hasPreview = Previews().Count > 0;
            tsmiUpdate.Enabled = hasPreview;
            btnCopyAll.Enabled = hasPreview;
            btnExportAll.Enabled = hasPreview;
        }

        /// <summary>
        /// 解析 <c>rtxRawData</c>，每個 Section 產生一張預覽。
        /// </summary>
        private void RunAnalysis()
        {
            Log("Analysis start");
            var sections = IniAnalyzer.ParseAll(rtxRawData.Text, out IList<string> warnings);
            foreach (var warning in warnings) Log(warning);

            ShowPreviews(sections, new List<SectionPreview>());

            Log(string.Format("Analysis done: {0} sections", sections.Count));
        }

        /// <summary>
        /// 以每個 Section 的屬性回寫 <c>rtxRawData</c>：Edit 過的用 Edit 結果，
        /// 其餘用目前文字解析出的內容（沒寫的屬性為型別預設值）。
        /// </summary>
        private void RunUpdate()
        {
            Log("Update start");
            var parsed = IniAnalyzer.ParseAll(rtxRawData.Text, out IList<string> warnings);
            foreach (var warning in warnings) Log(warning);
            if (parsed.Count == 0)
            {
                Log("Update aborted");
                return;
            }

            var previous = Previews();
            var sections = parsed
                .Select(x => previous.FirstOrDefault(p => p.IsEdited && p.Model.Name == x.Name)?.Model ?? x)
                .ToList();

            var text = rtxRawData.Text;
            foreach (var model in sections)
            {
                if (IniSectionText.TryReplace(text, model.Name, IniWriter.Write(model), out string replaced))
                    text = replaced;
                else
                    Log("ERROR section [" + model.Name + "] not found in ini text");
            }

            rtxRawData.Text = text;
            ShowPreviews(sections, previous);
            Log(string.Format("Update done: {0} sections", sections.Count));
        }

        // 重建預覽；previous 中同名 Section 的 BaseName 與 Edit 紀錄會沿用
        private void ShowPreviews(IList<SectionModel> sections, IList<SectionPreview> previous)
        {
            pnlInformation.SuspendLayout();
            try
            {
                ClearPreviews();

                // Dock = Top 時後加入的排在上面，反序加入才會與 ini 順序一致。
                foreach (var model in sections.Reverse())
                {
                    var old = previous.FirstOrDefault(x => x.Model.Name == model.Name);
                    pnlInformation.Controls.Add(CreatePreview(model, old));
                }
            }
            finally
            {
                pnlInformation.ResumeLayout(true);
            }

            UpdateCommandState();
        }

        private SectionPreview CreatePreview(SectionModel model, SectionPreview old)
        {
            var preview = new SectionPreview { Dock = DockStyle.Top, Log = Log };
            preview.SectionChanged += SectionPreview_SectionChanged;
            preview.DeleteRequested += SectionPreview_DeleteRequested;
            preview.LoadSection(model, Namespace, old?.BaseName ?? NamingHelper.ToSafeIdentifier(model.Name));
            preview.IsEdited = old != null && old.IsEdited;
            return preview;
        }

        private void SectionPreview_SectionChanged(object sender, SectionChangedEventArgs e)
        {
            var preview = (SectionPreview)sender;
            var model = preview.Model;

            if (IniSectionText.TryReplace(rtxRawData.Text, model.Name, IniWriter.Write(model), out string text))
            {
                rtxRawData.Text = text;
                Log("Section updated: " + model.Name);
            }
            else
            {
                Log("ERROR section [" + model.Name + "] not found in ini text; preview updated only, run Analysis (F5)");
            }

            if (e.NamespaceChanged) Namespace = preview.Namespace;
        }

        private void SectionPreview_DeleteRequested(object sender, EventArgs e)
        {
            var preview = (SectionPreview)sender;
            var name = preview.Model.Name;

            if (MessageBox.Show(this, "要刪除 Section [" + name + "] 嗎？", Caption,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            if (IniSectionText.TryRemove(rtxRawData.Text, name, out string text))
            {
                rtxRawData.Text = text;
                Log("Section deleted: " + name);
            }
            else
            {
                Log("ERROR section [" + name + "] not found in ini text; preview removed only");
            }

            preview.Dispose();
            UpdateCommandState();
        }

        // 依 ini 順序（Dock = Top 的加入順序相反）取出可輸出的預覽，無法產生腳本的記 Log 後略過
        private IList<SectionPreview> ExportablePreviews()
        {
            var result = new List<SectionPreview>();
            foreach (var preview in Previews().Reverse())
            {
                if (preview.Script != null) result.Add(preview);
                else Log("WARN skipped invalid section: " + preview.Model.Name);
            }

            return result;
        }

        private void BtnCopyAll_Click(object sender, EventArgs e)
        {
            var previews = ExportablePreviews();
            if (previews.Count == 0)
            {
                Log("Copy All aborted: no valid section");
                return;
            }

            if (!ClipboardExporter.CopyToClipboard(previews.Select(x => x.Script).ToList(), out string error))
            {
                Log("ERROR copy failed: " + error);
                return;
            }

            Log(string.Format("Copied {0} sections to clipboard", previews.Count));
        }

        private void BtnExportAll_Click(object sender, EventArgs e)
        {
            Log("Export All start");
            var total = Previews().Count;
            var previews = ExportablePreviews();
            if (previews.Count == 0)
            {
                Log("Export All aborted: no valid section");
                return;
            }

            // 同名 BaseName 會寫進同一個資料夾而互相覆蓋
            var duplicates = previews
                .GroupBy(x => x.Script.BaseName, StringComparer.OrdinalIgnoreCase)
                .Where(x => x.Count() > 1)
                .Select(x => x.Key)
                .ToList();
            if (duplicates.Count > 0)
            {
                Log("ERROR duplicate BaseName: " + string.Join(", ", duplicates));
                Log("Export All aborted");
                return;
            }

            using (var dialog = new FolderSelectDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    Log("Export All cancelled");
                    return;
                }

                var directory = Path.Combine(dialog.DirectoryPath, Namespace);
                if (!ConfirmExportAll(directory, previews, total - previews.Count))
                {
                    Log("Export All cancelled");
                    return;
                }

                var exported = previews.Count(x => x.WriteExportFiles(directory));
                Log(string.Format("Export All done: {0}/{1} sections", exported, previews.Count));
            }
        }

        // 整批只問這一次，已存在的檔案也併在這裡提醒
        private bool ConfirmExportAll(string directory, IList<SectionPreview> previews, int skipped)
        {
            var lines = new List<string>
            {
                string.Format("將輸出 {0} 個 Section 到：", previews.Count),
                directory
            };
            if (skipped > 0) lines.Add(string.Format("另有 {0} 個 Section 無法產生，將略過（詳見 Log）。", skipped));

            var existing = previews.Sum(p => p.ExportFileNames()
                .Count(f => File.Exists(Path.Combine(p.ExportDirectory(directory), f))));
            if (existing > 0) lines.Add(string.Format("其中 {0} 個檔案已存在，將會覆寫。", existing));

            return MessageBox.Show(this, string.Join(Environment.NewLine, lines), "Export All",
                MessageBoxButtons.OKCancel,
                existing > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information) == DialogResult.OK;
        }

        private void TsmiNew_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscard()) return;

            rtxRawData.Clear();
            _savedText = rtxRawData.Text;
            _filePath = null;
            ClearPreviews();
            Namespace = DefaultNamespace;
            Log("New");
        }

        private void TsmiOpen_Click(object sender, EventArgs e)
        {
            if (!ConfirmDiscard()) return;

            using (var dialog = new OpenFileDialog { Filter = IniFileFilter })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                string text;
                try
                {
                    text = File.ReadAllText(dialog.FileName);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Log("ERROR open failed: " + ex.Message);
                    return;
                }

                Log("Opened " + dialog.FileName);
                _filePath = dialog.FileName;
                ClearPreviews();
                rtxRawData.Text = text;
                _savedText = rtxRawData.Text;
                Namespace = NamingHelper.ToSafeIdentifier(Path.GetFileNameWithoutExtension(dialog.FileName));
                RunAnalysis();
            }
        }

        private void TsmiAnalysis_Click(object sender, EventArgs e)
        {
            RunAnalysis();
        }

        private void TsmiUpdate_Click(object sender, EventArgs e)
        {
            RunUpdate();
        }

        #endregion Sections

        #region File

        private const string IniFileFilter = "ini|*.ini|All|*.*";

        // 目前編輯中的檔案；null 表示尚未開檔或存檔
        private string _filePath;

        // 上次開檔、存檔或 New 時的內容，用來判斷有沒有未儲存的變更
        private string _savedText = string.Empty;

        // RichTextBox 在 handle 建立前後回傳的換行不同，比較前先統一
        private bool HasUnsavedChanges => !string.Equals(
            rtxRawData.Text.Replace("\r\n", "\n"), _savedText.Replace("\r\n", "\n"), StringComparison.Ordinal);

        /// <inheritdoc />
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!e.Cancel && !ConfirmDiscard()) e.Cancel = true;
        }

        // 有未儲存的變更時詢問是否儲存；回傳 false 表示呼叫端應中止目前動作
        private bool ConfirmDiscard()
        {
            if (!HasUnsavedChanges) return true;

            var answer = MessageBox.Show(this, "有尚未儲存的變更，要儲存嗎？", Caption,
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (answer == DialogResult.No) return true;
            if (answer != DialogResult.Yes) return false;

            // 存檔被取消或失敗時不可繼續
            Save();
            return !HasUnsavedChanges;
        }

        private void Save()
        {
            if (_filePath == null) SaveAs();
            else SaveTo(_filePath);
        }

        private void TsmiSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void TsmiSaveAs_Click(object sender, EventArgs e)
        {
            SaveAs();
        }

        private void TsmiExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SaveAs()
        {
            using (var dialog = new SaveFileDialog { Filter = IniFileFilter, DefaultExt = "ini" })
            {
                if (_filePath != null)
                {
                    dialog.InitialDirectory = Path.GetDirectoryName(_filePath);
                    dialog.FileName = Path.GetFileName(_filePath);
                }

                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                SaveTo(dialog.FileName);
            }
        }

        // 寫成 UTF-8（含 BOM）、CRLF；成功後之後的 Save 都寫到這個檔
        private void SaveTo(string path)
        {
            var text = rtxRawData.Text.Replace("\r\n", "\n").Replace("\n", "\r\n");
            try
            {
                File.WriteAllText(path, text, new UTF8Encoding(true));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Log("ERROR save failed: " + ex.Message);
                return;
            }

            _filePath = path;
            _savedText = rtxRawData.Text;
            Log("Saved " + path);
        }

        #endregion File
    }
}