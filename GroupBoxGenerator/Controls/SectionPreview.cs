using AggregateUtilityCore.UtilityFiles.IniConfig;
using GroupBoxGenerator.Dialogs;
using GroupBoxGenerator.Models;
using GroupBoxGenerator.Output;
using GroupBoxGenerator.Scripting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GroupBoxGenerator.Controls
{
    /// <summary>
    /// 單一 Section 的預覽，附 Delete／Edit／Copy／Export。高度隨 GroupBox 內容調整。
    /// </summary>
    public partial class SectionPreview : UserControl
    {
        private string _namespace = string.Empty;

        /// <summary>目前畫出的 GroupBox 或錯誤訊息。</summary>
        private Control _content;

        /// <summary>
        /// 建立空的預覽，之後以 <see cref="LoadSection"/> 填入資料。
        /// </summary>
        public SectionPreview()
        {
            InitializeComponent();
        }

        /// <summary>Edit 按 OK 後觸發。</summary>
        public event EventHandler<SectionChangedEventArgs> SectionChanged;

        /// <summary>按下 Delete 時觸發；實際刪除由訂閱端處理。</summary>
        public event EventHandler DeleteRequested;

        /// <summary>目前的 Section。</summary>
        [Browsable(false)]
        public ConfigSection Model { get; private set; }

        /// <summary>Namespace。設定時只重建腳本，版面與它無關。</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Namespace
        {
            get => _namespace;
            set
            {
                if (string.Equals(_namespace, value, StringComparison.Ordinal)) return;
                _namespace = value;
                if (Model != null) BuildScript();
            }
        }

        /// <summary>BaseName。</summary>
        [Browsable(false)]
        public string BaseName { get; private set; }

        /// <summary>目前的腳本；驗證不過時為 <c>null</c>。</summary>
        [Browsable(false)]
        public GenerationScript Script { get; private set; }

        /// <summary>這個 Section 是否在 Edit 按過 OK。</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEdited { get; set; }

        /// <summary>Log 輸出目的地；<c>null</c> 時不記錄。</summary>
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action<string> Log { get; set; }

        /// <summary>
        /// 載入一個 Section 並畫出預覽。
        /// </summary>
        public void LoadSection(ConfigSection model, string ns, string baseName)
        {
            Model = model;
            _namespace = ns;
            BaseName = baseName;
            Render();
        }

        private void BuildScript()
        {
            var script = ScriptBuilder.Build(Model, Namespace, BaseName, Font);
            var valid = ScriptValidator.Validate(script, out IList<string> errors);
            if (!valid)
            {
                foreach (var error in errors) WriteLog("ERROR [" + Model.Name + "] " + error);
            }

            Script = valid ? script : null;
            btnCopy.Enabled = valid;
            btnExport.Enabled = valid;
        }

        private void Render()
        {
            BuildScript();

            if (_content != null)
            {
                pnlGroupBox.Controls.Remove(_content);
                _content.Dispose();
            }

            tipKeyInfo.RemoveAll();
            _content = Script != null
                ? (Control)CustomGroupBoxRenderer.Build(Script, tipKeyInfo)
                : new Label
                {
                    AutoSize = true,
                    ForeColor = Color.Red,
                    Text = "[" + Model.Name + "] 無法產生預覽，詳見 Log。"
                };
            pnlGroupBox.AutoScrollPosition = Point.Empty;
            pnlGroupBox.Controls.Add(_content);
            UpdatePreviewHeight();
        }

        private void UpdatePreviewHeight()
        {
            if (_content == null) return;

            // 邊框佔掉可視區，不加回去內容會差幾個像素而出現垂直捲軸。
            var border = BorderThickness(pnlGroupBox.BorderStyle);
            var height = _content.Height + border.Height + pnlGroupBox.Margin.Vertical;
            if (_content.Width > pnlGroupBox.Width - border.Width) height += SystemInformation.HorizontalScrollBarHeight;
            height = Math.Max(btnEdit.Height + btnEdit.Margin.Vertical, height);
            if (Height != height) Height = height;
        }

        /// <summary>
        /// 邊框兩側合計的寬高。
        /// </summary>
        private static Size BorderThickness(BorderStyle style)
        {
            if (style == BorderStyle.None) return Size.Empty;
            var side = style == BorderStyle.FixedSingle ? SystemInformation.BorderSize : SystemInformation.Border3DSize;
            return new Size(side.Width * 2, side.Height * 2);
        }

        private void PnlGroupBox_SizeChanged(object sender, EventArgs e)
        {
            // 這個事件發生在版面計算途中，當下改 Height 不會重新排版，延後到計算完再改。
            if (IsHandleCreated) BeginInvoke((Action)UpdatePreviewHeight);
            else UpdatePreviewHeight();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            DeleteRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            using (var form = new SectionSettingDialog(Model, Namespace, BaseName, Log))
            {
                if (form.ShowDialog(FindForm()) != DialogResult.OK) return;

                var namespaceChanged = !string.Equals(Namespace, form.Namespace, StringComparison.Ordinal);
                LoadSection(form.Model, form.Namespace, form.BaseName);
                IsEdited = true;
                SectionChanged?.Invoke(this, new SectionChangedEventArgs(namespaceChanged));
            }
        }

        private void BtnCopy_Click(object sender, EventArgs e)
        {
            if (Script == null) return;

            if (!ClipboardExporter.CopyToClipboard(Script, out string error))
            {
                WriteLog("ERROR copy failed: " + error);
                return;
            }

            tipCopied.Show("已複製", btnCopy, 0, -28, 1500);
            WriteLog("Copied " + Script.Layout.GroupBoxName + " to clipboard");
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (Script == null) return;

            WriteLog("Export start: " + Model.Name);

            if (!ScriptValidator.Validate(Script, out IList<string> errors))
            {
                foreach (var error in errors) WriteLog("ERROR " + error);
                WriteLog("Export aborted");
                return;
            }

            if (!ConfirmExport(Script))
            {
                WriteLog("Export cancelled");
                return;
            }

            using (var dialog = new FolderSelectDialog())
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                {
                    WriteLog("Export cancelled");
                    return;
                }

                var directory = ExportDirectory(dialog.DirectoryPath);
                if (!ConfirmOverwrite(directory, ExportFileNames()))
                {
                    WriteLog("Export cancelled (overwrite declined)");
                    return;
                }

                if (!WriteExportFiles(dialog.DirectoryPath)) return;
            }

            WriteLog("Export done");
        }

        /// <summary>
        /// 輸出到 <paramref name="parentDirectory"/> 時實際寫入的資料夾（其下以 BaseName 命名）。
        /// <see cref="Script"/> 不可為 <c>null</c>。
        /// </summary>
        public string ExportDirectory(string parentDirectory)
        {
            return Path.Combine(parentDirectory, Script.BaseName);
        }

        /// <summary>
        /// 匯出會產生的檔名。<see cref="Script"/> 不可為 <c>null</c>。
        /// </summary>
        public IList<string> ExportFileNames()
        {
            return new[]
            {
                CodeGenerator.ControlFileName(Script),
                CodeGenerator.DesignerFileName(Script),
                CodeGenerator.SettingFileName(Script),
                CodeGenerator.BinderFileName(Script)
            };
        }

        /// <summary>
        /// 把四個檔案寫到 <see cref="ExportDirectory"/>，同名檔直接覆寫（覆寫確認由呼叫端負責）。
        /// <see cref="Script"/> 不可為 <c>null</c>。
        /// </summary>
        /// <returns>全部寫入成功時為 <c>true</c>；失敗原因寫入 Log。</returns>
        public bool WriteExportFiles(string parentDirectory)
        {
            var files = new Dictionary<string, string>
            {
                { CodeGenerator.ControlFileName(Script), CodeGenerator.GenerateControl(Script) },
                { CodeGenerator.DesignerFileName(Script), CodeGenerator.GenerateDesigner(Script) },
                { CodeGenerator.SettingFileName(Script), CodeGenerator.GenerateSetting(Script) },
                { CodeGenerator.BinderFileName(Script), CodeGenerator.GenerateBinder(Script) }
            };

            var directory = ExportDirectory(parentDirectory);
            try
            {
                Directory.CreateDirectory(directory);
                foreach (var file in files)
                {
                    var path = Path.Combine(directory, file.Key);
                    File.WriteAllText(path, file.Value, new UTF8Encoding(true));
                    WriteLog("Wrote " + path);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                WriteLog("ERROR export failed: " + ex.Message);
                return false;
            }

            return true;
        }

        private void WriteLog(string line)
        {
            Log?.Invoke(line);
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
                "按「確定」後選擇父資料夾，檔案輸出到其下的 " + script.BaseName + " 資料夾。"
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
    }

    /// <summary>
    /// <see cref="SectionPreview.SectionChanged"/> 的事件資料。
    /// </summary>
    public class SectionChangedEventArgs : EventArgs
    {
        /// <summary>
        /// 建立事件資料。
        /// </summary>
        public SectionChangedEventArgs(bool namespaceChanged)
        {
            NamespaceChanged = namespaceChanged;
        }

        /// <summary>這次編輯是否改了 Namespace。</summary>
        public bool NamespaceChanged { get; }
    }
}