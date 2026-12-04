using AggregateUtilityCore.UtilityFiles.IniConfig;
using GroupBoxGenerator.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace GroupBoxGenerator.Dialogs
{
    /// <summary>
    /// 編輯單一 Section 的對話框。編輯的是副本，按 OK 且通過驗證後呼叫端才取用結果。
    /// </summary>
    public partial class SectionSettingDialog : Form
    {
        /// <summary>
        /// 僅供 Designer 使用。
        /// </summary>
        public SectionSettingDialog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 以指定 Section 的副本開啟編輯器。
        /// </summary>
        /// <param name="model">來源 model，不會被修改。</param>
        /// <param name="ns">Namespace。</param>
        /// <param name="baseName">BaseName。</param>
        /// <param name="log">Log 輸出目的地。</param>
        public SectionSettingDialog(ConfigSection model, string ns, string baseName, Action<string> log)
            : this()
        {
            sectionSetting.Log = log;
            sectionSetting.LoadSection(model.Clone(), ns, baseName);
        }

        /// <summary>OK 後的 Section。</summary>
        public ConfigSection Model { get; private set; }

        /// <summary>OK 後的 Namespace。</summary>
        public string Namespace { get; private set; }

        /// <summary>OK 後的 BaseName。</summary>
        public string BaseName { get; private set; }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (!sectionSetting.TryBuildScript(out GenerationScript _, out IList<string> errors))
            {
                DialogResult = DialogResult.None;
                MessageBox.Show(this, string.Join(Environment.NewLine, errors), Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Model = sectionSetting.Model;
            Namespace = sectionSetting.Namespace;
            BaseName = sectionSetting.BaseName;
        }
    }
}