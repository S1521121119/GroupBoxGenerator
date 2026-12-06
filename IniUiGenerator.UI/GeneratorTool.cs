using IniUiGenerator.Core;
using IniUiGenerator.Core.IniConfig;
using IniUiGenerator.Core.Output;
using IniUiGenerator.Core.Scripting;
using IniUiGenerator.UI.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;

namespace IniUiGenerator.UI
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
            var hostAssembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
            Version = hostAssembly.GetName().Version;
            if (!string.IsNullOrEmpty(hostAssembly.Location) && File.Exists(hostAssembly.Location))
            {
                ReleaseDate = File.GetLastWriteTime(hostAssembly.Location);
            }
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

        // 啟動時的 Namespace 與範例 ini
        private void InitializeTextBox()
        {
            Namespace = DefaultNamespace;
            rtxRawData.Text = CreateDemoDocument().ToText();
            _savedText = rtxRawData.Text;
        }

        // 在建構子的 InitializeComponent() 之後呼叫。初始位置與分隔線比例以 Designer 的 splBody 為準
        // （Orientation：Vertical → Right、Horizontal → Bottom）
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

        private const string DefaultNamespace = IniUiEngine.DefaultNamespace;

        // 沒寫 Name 時以 key 拆詞；Enum／Bool 沒標 (*) 時以 ini 當下的值作為預設值
        private static readonly ConfigParseOptions ParseOptions = IniUiEngine.CreateDefaultParseOptions();

        // 已套用到各預覽的 Namespace，用來判斷 txtNamespace 有沒有變更
        private string _appliedNamespace = DefaultNamespace;

        /// <summary>全部 Section 共用的 Namespace，即 <c>txtNamespace</c> 的內容（已 Trim）。</summary>
        public string Namespace
        {
            get => txtNamespace.Text.Trim();
            set
            {
                txtNamespace.Text = value;
                ApplyNamespace();
            }
        }

        // 把 txtNamespace 的內容套用到所有預覽。手動輸入在離開欄位或按 Enter 時才套用，
        // 避免逐字輸入的中間狀態讓每張預覽重建腳本並洗版 Log
        private void ApplyNamespace()
        {
            var value = Namespace;
            if (string.Equals(_appliedNamespace, value, StringComparison.Ordinal)) return;

            _appliedNamespace = value;
            Log("Namespace: " + value);
            foreach (var preview in Previews()) preview.Namespace = value;
        }

        private void TxtNamespace_Leave(object sender, EventArgs e)
        {
            ApplyNamespace();
        }

        private void TxtNamespace_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            ApplyNamespace();
        }

        // 啟動時顯示的範例，每種型別各一個 Key
        private static ConfigDocument CreateDemoDocument()
        {
            var document = new ConfigDocument();
            var section = document.GetOrAddSection("Demo");
            section.Add(new ConfigInt { Key = "Key A", Value = 1 });
            section.Add(new ConfigDouble { Key = "Key B", Value = 2.2 });
            section.Add(new ConfigBool { Key = "Key C", Value = true, Default = true });
            section.Add(new ConfigText { Key = "Key D", Value = "Test" });

            var choice = new ConfigEnum { Key = "Key E", Value = "E", Default = "E" };
            choice.Options.AddRange(new[] { "A", "B", "C", "D", "E" }.Select(x => new ConfigOption(x, string.Empty)));
            section.Add(choice);

            return document;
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
            var document = ParseAndLog();

            ShowPreviews(document.Sections, new List<SectionPreview>());

            Log(string.Format("Analysis done: {0} sections", document.Sections.Count));
        }

        // 解析 rtxRawData，警告與各 Section 的摘要寫進 Log
        private ConfigDocument ParseAndLog()
        {
            var document = ConfigDocument.Parse(rtxRawData.Text, out IList<string> warnings, ParseOptions);
            foreach (var warning in warnings) Log("WARN " + warning);

            if (document.Sections.Count == 0) Log("ERROR no section found");
            foreach (var section in document.Sections)
                Log(string.Format("Section: {0} ({1} keys)", section.Name, section.Items.Count));

            return document;
        }

        // 以 model 取代 ini 文字中的同名 Section，整份重新輸出；找不到時回傳 false
        private bool TryReplaceSection(ConfigSection model)
        {
            var document = ConfigDocument.Parse(rtxRawData.Text, out _, ParseOptions);
            var index = document.Sections.FindIndex(x => x.Name == model.Name);
            if (index < 0) return false;

            document.Sections[index] = model;
            rtxRawData.Text = document.ToText();
            return true;
        }

        // 從 ini 文字移除指定 Section，整份重新輸出；找不到時回傳 false
        private bool TryRemoveSection(string name)
        {
            var document = ConfigDocument.Parse(rtxRawData.Text, out _, ParseOptions);
            if (document.Sections.RemoveAll(x => x.Name == name) == 0) return false;

            rtxRawData.Text = document.ToText();
            return true;
        }

        /// <summary>
        /// 以每個 Section 的屬性回寫 <c>rtxRawData</c>：Edit 過的用 Edit 結果，
        /// 其餘用目前文字解析出的內容（沒寫的屬性為型別預設值）。
        /// </summary>
        private void RunUpdate()
        {
            Log("Update start");
            var document = ParseAndLog();
            if (document.Sections.Count == 0)
            {
                Log("Update aborted");
                return;
            }

            var previous = Previews();
            var sections = document.Sections;
            for (var i = 0; i < sections.Count; i++)
            {
                var edited = previous.FirstOrDefault(p => p.IsEdited && p.Model.Name == sections[i].Name);
                if (edited != null) sections[i] = edited.Model;
            }

            rtxRawData.Text = document.ToText();
            ShowPreviews(sections, previous);
            Log(string.Format("Update done: {0} sections", sections.Count));
        }

        // 重建預覽；previous 中同名 Section 的 BaseName 與 Edit 紀錄會沿用
        private void ShowPreviews(IList<ConfigSection> sections, IList<SectionPreview> previous)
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

        private SectionPreview CreatePreview(ConfigSection model, SectionPreview old)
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

            if (TryReplaceSection(model))
            {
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

            if (TryRemoveSection(name))
            {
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