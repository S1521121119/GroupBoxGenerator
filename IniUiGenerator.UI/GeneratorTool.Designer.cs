namespace IniUiGenerator.UI
{
    partial class GeneratorTool
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GeneratorTool));
            this.msMenu = new System.Windows.Forms.MenuStrip();
            this.tsmiFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiNew = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSave = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.tssFileExit = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiExit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTools = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAnalysis = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiUpdate = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiView = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDockPanel = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiFloatPanel = new System.Windows.Forms.ToolStripMenuItem();
            this.tssPanelMode = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiPanelPosition = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPositionRight = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPositionBottom = new System.Windows.Forms.ToolStripMenuItem();
            this.ssStatus = new System.Windows.Forms.StatusStrip();
            this.tslblNull = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslblVersionTitle = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslblVersionValue = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslblReleaseDateTitle = new System.Windows.Forms.ToolStripStatusLabel();
            this.tslblReleaseDateValue = new System.Windows.Forms.ToolStripStatusLabel();
            this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHead = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.splBody = new System.Windows.Forms.SplitContainer();
            this.pnlExecuteZone = new System.Windows.Forms.Panel();
            this.splExecute = new System.Windows.Forms.SplitContainer();
            this.rtxRawData = new IniUiGenerator.UI.Controls.LineScrollRichTextBox();
            this.rtxLogBox = new IniUiGenerator.UI.Controls.LineScrollRichTextBox();
            this.tlpInformation = new System.Windows.Forms.TableLayoutPanel();
            this.pnlInformationTools = new System.Windows.Forms.Panel();
            this.btnCopyAll = new System.Windows.Forms.Button();
            this.btnExportAll = new System.Windows.Forms.Button();
            this.pnlInformation = new System.Windows.Forms.Panel();
            this.txtNamespace = new System.Windows.Forms.TextBox();
            this.lblNamespace = new System.Windows.Forms.Label();
            this.msMenu.SuspendLayout();
            this.ssStatus.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlHead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splBody)).BeginInit();
            this.splBody.Panel1.SuspendLayout();
            this.splBody.Panel2.SuspendLayout();
            this.splBody.SuspendLayout();
            this.pnlExecuteZone.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splExecute)).BeginInit();
            this.splExecute.Panel1.SuspendLayout();
            this.splExecute.Panel2.SuspendLayout();
            this.splExecute.SuspendLayout();
            this.tlpInformation.SuspendLayout();
            this.pnlInformationTools.SuspendLayout();
            this.SuspendLayout();
            // 
            // msMenu
            // 
            this.msMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiFile,
            this.tsmiTools,
            this.tsmiView});
            this.msMenu.Location = new System.Drawing.Point(0, 0);
            this.msMenu.Name = "msMenu";
            this.msMenu.Size = new System.Drawing.Size(800, 24);
            this.msMenu.TabIndex = 2;
            this.msMenu.Text = "menuStrip1";
            // 
            // tsmiFile
            // 
            this.tsmiFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiNew,
            this.tsmiOpen,
            this.tsmiSave,
            this.tsmiSaveAs,
            this.tssFileExit,
            this.tsmiExit});
            this.tsmiFile.Name = "tsmiFile";
            this.tsmiFile.Size = new System.Drawing.Size(37, 20);
            this.tsmiFile.Text = "File";
            // 
            // tsmiNew
            // 
            this.tsmiNew.Name = "tsmiNew";
            this.tsmiNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.tsmiNew.Size = new System.Drawing.Size(184, 22);
            this.tsmiNew.Text = "&New";
            this.tsmiNew.Click += new System.EventHandler(this.TsmiNew_Click);
            // 
            // tsmiOpen
            // 
            this.tsmiOpen.Name = "tsmiOpen";
            this.tsmiOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.tsmiOpen.Size = new System.Drawing.Size(184, 22);
            this.tsmiOpen.Text = "&Open";
            this.tsmiOpen.Click += new System.EventHandler(this.TsmiOpen_Click);
            // 
            // tsmiSave
            // 
            this.tsmiSave.Name = "tsmiSave";
            this.tsmiSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.tsmiSave.Size = new System.Drawing.Size(184, 22);
            this.tsmiSave.Text = "&Save";
            this.tsmiSave.Click += new System.EventHandler(this.TsmiSave_Click);
            // 
            // tsmiSaveAs
            // 
            this.tsmiSaveAs.Name = "tsmiSaveAs";
            this.tsmiSaveAs.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.tsmiSaveAs.Size = new System.Drawing.Size(184, 22);
            this.tsmiSaveAs.Text = "Save as";
            this.tsmiSaveAs.Click += new System.EventHandler(this.TsmiSaveAs_Click);
            // 
            // tssFileExit
            // 
            this.tssFileExit.Name = "tssFileExit";
            this.tssFileExit.Size = new System.Drawing.Size(181, 6);
            // 
            // tsmiExit
            // 
            this.tsmiExit.Name = "tsmiExit";
            this.tsmiExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4)));
            this.tsmiExit.Size = new System.Drawing.Size(184, 22);
            this.tsmiExit.Text = "Exit";
            this.tsmiExit.Click += new System.EventHandler(this.TsmiExit_Click);
            // 
            // tsmiTools
            // 
            this.tsmiTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiAnalysis,
            this.tsmiUpdate});
            this.tsmiTools.Name = "tsmiTools";
            this.tsmiTools.Size = new System.Drawing.Size(47, 20);
            this.tsmiTools.Text = "Tools";
            // 
            // tsmiAnalysis
            // 
            this.tsmiAnalysis.Name = "tsmiAnalysis";
            this.tsmiAnalysis.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.tsmiAnalysis.Size = new System.Drawing.Size(136, 22);
            this.tsmiAnalysis.Text = "Analysis";
            this.tsmiAnalysis.Click += new System.EventHandler(this.TsmiAnalysis_Click);
            // 
            // tsmiUpdate
            // 
            this.tsmiUpdate.Enabled = false;
            this.tsmiUpdate.Name = "tsmiUpdate";
            this.tsmiUpdate.ShortcutKeys = System.Windows.Forms.Keys.F6;
            this.tsmiUpdate.Size = new System.Drawing.Size(136, 22);
            this.tsmiUpdate.Text = "Update";
            this.tsmiUpdate.Click += new System.EventHandler(this.TsmiUpdate_Click);
            // 
            // tsmiView
            // 
            this.tsmiView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDockPanel,
            this.tsmiFloatPanel,
            this.tssPanelMode,
            this.tsmiPanelPosition});
            this.tsmiView.Name = "tsmiView";
            this.tsmiView.Size = new System.Drawing.Size(44, 20);
            this.tsmiView.Text = "View";
            // 
            // tsmiDockPanel
            // 
            this.tsmiDockPanel.Checked = true;
            this.tsmiDockPanel.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmiDockPanel.Name = "tsmiDockPanel";
            this.tsmiDockPanel.Size = new System.Drawing.Size(149, 22);
            this.tsmiDockPanel.Text = "Dock Panel";
            this.tsmiDockPanel.Click += new System.EventHandler(this.TsmiPanelMode_Click);
            // 
            // tsmiFloatPanel
            // 
            this.tsmiFloatPanel.Name = "tsmiFloatPanel";
            this.tsmiFloatPanel.Size = new System.Drawing.Size(149, 22);
            this.tsmiFloatPanel.Text = "Float Panel";
            this.tsmiFloatPanel.Click += new System.EventHandler(this.TsmiPanelMode_Click);
            // 
            // tssPanelMode
            // 
            this.tssPanelMode.Name = "tssPanelMode";
            this.tssPanelMode.Size = new System.Drawing.Size(146, 6);
            // 
            // tsmiPanelPosition
            // 
            this.tsmiPanelPosition.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiPositionRight,
            this.tsmiPositionBottom});
            this.tsmiPanelPosition.Name = "tsmiPanelPosition";
            this.tsmiPanelPosition.Size = new System.Drawing.Size(149, 22);
            this.tsmiPanelPosition.Text = "Panel Position";
            // 
            // tsmiPositionRight
            // 
            this.tsmiPositionRight.Name = "tsmiPositionRight";
            this.tsmiPositionRight.Size = new System.Drawing.Size(114, 22);
            this.tsmiPositionRight.Text = "Right";
            this.tsmiPositionRight.Click += new System.EventHandler(this.TsmiPanelPosition_Click);
            // 
            // tsmiPositionBottom
            // 
            this.tsmiPositionBottom.Name = "tsmiPositionBottom";
            this.tsmiPositionBottom.Size = new System.Drawing.Size(114, 22);
            this.tsmiPositionBottom.Text = "Bottom";
            this.tsmiPositionBottom.Click += new System.EventHandler(this.TsmiPanelPosition_Click);
            // 
            // ssStatus
            // 
            this.ssStatus.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblNull,
            this.tslblVersionTitle,
            this.tslblVersionValue,
            this.tslblReleaseDateTitle,
            this.tslblReleaseDateValue});
            this.ssStatus.Location = new System.Drawing.Point(0, 426);
            this.ssStatus.Name = "ssStatus";
            this.ssStatus.Size = new System.Drawing.Size(800, 24);
            this.ssStatus.TabIndex = 1;
            this.ssStatus.Text = "statusStrip1";
            // 
            // tslblNull
            // 
            this.tslblNull.Name = "tslblNull";
            this.tslblNull.Size = new System.Drawing.Size(590, 19);
            this.tslblNull.Spring = true;
            // 
            // tslblVersionTitle
            // 
            this.tslblVersionTitle.Name = "tslblVersionTitle";
            this.tslblVersionTitle.Size = new System.Drawing.Size(48, 19);
            this.tslblVersionTitle.Text = "Version:";
            // 
            // tslblVersionValue
            // 
            this.tslblVersionValue.Name = "tslblVersionValue";
            this.tslblVersionValue.Size = new System.Drawing.Size(35, 19);
            this.tslblVersionValue.Text = "Value";
            // 
            // tslblReleaseDateTitle
            // 
            this.tslblReleaseDateTitle.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tslblReleaseDateTitle.Name = "tslblReleaseDateTitle";
            this.tslblReleaseDateTitle.Size = new System.Drawing.Size(77, 19);
            this.tslblReleaseDateTitle.Text = "ReleaseDate:";
            // 
            // tslblReleaseDateValue
            // 
            this.tslblReleaseDateValue.Name = "tslblReleaseDateValue";
            this.tslblReleaseDateValue.Size = new System.Drawing.Size(35, 19);
            this.tslblReleaseDateValue.Text = "Value";
            // 
            // tlpMain
            // 
            this.tlpMain.ColumnCount = 1;
            this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Controls.Add(this.pnlHead, 0, 0);
            this.tlpMain.Controls.Add(this.splBody, 0, 1);
            this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMain.Location = new System.Drawing.Point(0, 24);
            this.tlpMain.Name = "tlpMain";
            this.tlpMain.RowCount = 2;
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 73F));
            this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMain.Size = new System.Drawing.Size(800, 402);
            this.tlpMain.TabIndex = 0;
            // 
            // pnlHead
            // 
            this.pnlHead.BackColor = System.Drawing.SystemColors.Control;
            this.pnlHead.Controls.Add(this.lblTitle);
            this.pnlHead.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHead.ForeColor = System.Drawing.Color.White;
            this.pnlHead.Location = new System.Drawing.Point(3, 3);
            this.pnlHead.Name = "pnlHead";
            this.pnlHead.Size = new System.Drawing.Size(794, 67);
            this.pnlHead.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(98)))), ((int)(((byte)(140)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Verdana", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(794, 67);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "DEMO_FORM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splBody
            // 
            this.splBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splBody.Location = new System.Drawing.Point(3, 76);
            this.splBody.Name = "splBody";
            // 
            // splBody.Panel1
            // 
            this.splBody.Panel1.Controls.Add(this.pnlExecuteZone);
            // 
            // splBody.Panel2
            // 
            this.splBody.Panel2.Controls.Add(this.tlpInformation);
            this.splBody.Size = new System.Drawing.Size(794, 323);
            this.splBody.SplitterDistance = 305;
            this.splBody.TabIndex = 1;
            // 
            // pnlExecuteZone
            // 
            this.pnlExecuteZone.Controls.Add(this.splExecute);
            this.pnlExecuteZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExecuteZone.Location = new System.Drawing.Point(0, 0);
            this.pnlExecuteZone.Name = "pnlExecuteZone";
            this.pnlExecuteZone.Size = new System.Drawing.Size(305, 323);
            this.pnlExecuteZone.TabIndex = 0;
            // 
            // splExecute
            // 
            this.splExecute.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splExecute.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splExecute.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splExecute.Location = new System.Drawing.Point(0, 0);
            this.splExecute.Name = "splExecute";
            this.splExecute.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splExecute.Panel1
            // 
            this.splExecute.Panel1.Controls.Add(this.rtxRawData);
            // 
            // splExecute.Panel2
            // 
            this.splExecute.Panel2.Controls.Add(this.rtxLogBox);
            this.splExecute.Size = new System.Drawing.Size(305, 323);
            this.splExecute.SplitterDistance = 220;
            this.splExecute.TabIndex = 0;
            // 
            // rtxRawData
            // 
            this.rtxRawData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtxRawData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtxRawData.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtxRawData.Location = new System.Drawing.Point(0, 0);
            this.rtxRawData.Name = "rtxRawData";
            this.rtxRawData.Size = new System.Drawing.Size(303, 218);
            this.rtxRawData.TabIndex = 0;
            this.rtxRawData.Text = "";
            // 
            // rtxLogBox
            // 
            this.rtxLogBox.BackColor = System.Drawing.SystemColors.Control;
            this.rtxLogBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtxLogBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtxLogBox.Font = new System.Drawing.Font("Consolas", 9F);
            this.rtxLogBox.Location = new System.Drawing.Point(0, 0);
            this.rtxLogBox.Name = "rtxLogBox";
            this.rtxLogBox.ReadOnly = true;
            this.rtxLogBox.Size = new System.Drawing.Size(303, 97);
            this.rtxLogBox.TabIndex = 0;
            this.rtxLogBox.Text = "";
            this.rtxLogBox.WordWrap = false;
            // 
            // tlpInformation
            // 
            this.tlpInformation.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tlpInformation.ColumnCount = 1;
            this.tlpInformation.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInformation.Controls.Add(this.pnlInformationTools, 0, 0);
            this.tlpInformation.Controls.Add(this.pnlInformation, 0, 1);
            this.tlpInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpInformation.Location = new System.Drawing.Point(0, 0);
            this.tlpInformation.Name = "tlpInformation";
            this.tlpInformation.RowCount = 2;
            this.tlpInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpInformation.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInformation.Size = new System.Drawing.Size(485, 323);
            this.tlpInformation.TabIndex = 1;
            // 
            // pnlInformationTools
            // 
            this.pnlInformationTools.Controls.Add(this.lblNamespace);
            this.pnlInformationTools.Controls.Add(this.txtNamespace);
            this.pnlInformationTools.Controls.Add(this.btnCopyAll);
            this.pnlInformationTools.Controls.Add(this.btnExportAll);
            this.pnlInformationTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInformationTools.Location = new System.Drawing.Point(4, 4);
            this.pnlInformationTools.Name = "pnlInformationTools";
            this.pnlInformationTools.Size = new System.Drawing.Size(477, 48);
            this.pnlInformationTools.TabIndex = 2;
            // 
            // btnCopyAll
            // 
            this.btnCopyAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopyAll.Enabled = false;
            this.btnCopyAll.Location = new System.Drawing.Point(317, 0);
            this.btnCopyAll.Name = "btnCopyAll";
            this.btnCopyAll.Size = new System.Drawing.Size(77, 48);
            this.btnCopyAll.TabIndex = 2;
            this.btnCopyAll.Text = "Copy All";
            this.btnCopyAll.UseVisualStyleBackColor = true;
            this.btnCopyAll.Click += new System.EventHandler(this.BtnCopyAll_Click);
            // 
            // btnExportAll
            // 
            this.btnExportAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportAll.Enabled = false;
            this.btnExportAll.Location = new System.Drawing.Point(400, 0);
            this.btnExportAll.Name = "btnExportAll";
            this.btnExportAll.Size = new System.Drawing.Size(77, 48);
            this.btnExportAll.TabIndex = 1;
            this.btnExportAll.Text = "Export All";
            this.btnExportAll.UseVisualStyleBackColor = true;
            this.btnExportAll.Click += new System.EventHandler(this.BtnExportAll_Click);
            // 
            // pnlInformation
            // 
            this.pnlInformation.AutoScroll = true;
            this.pnlInformation.BackColor = System.Drawing.SystemColors.Control;
            this.pnlInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInformation.Location = new System.Drawing.Point(4, 59);
            this.pnlInformation.Name = "pnlInformation";
            this.pnlInformation.Size = new System.Drawing.Size(477, 260);
            this.pnlInformation.TabIndex = 0;
            // 
            // txtNamespace
            // 
            this.txtNamespace.Location = new System.Drawing.Point(71, 13);
            this.txtNamespace.Name = "txtNamespace";
            this.txtNamespace.Size = new System.Drawing.Size(126, 22);
            this.txtNamespace.TabIndex = 1;
            this.txtNamespace.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtNamespace_KeyDown);
            this.txtNamespace.Leave += new System.EventHandler(this.TxtNamespace_Leave);
            //
            // lblNamespace
            // 
            this.lblNamespace.AutoSize = true;
            this.lblNamespace.Location = new System.Drawing.Point(3, 18);
            this.lblNamespace.Name = "lblNamespace";
            this.lblNamespace.Size = new System.Drawing.Size(57, 12);
            this.lblNamespace.TabIndex = 3;
            this.lblNamespace.Text = "Namespace";
            // 
            // GeneratorTool
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.ssStatus);
            this.Controls.Add(this.msMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "GeneratorTool";
            this.Text = "GeneratorTool";
            this.msMenu.ResumeLayout(false);
            this.msMenu.PerformLayout();
            this.ssStatus.ResumeLayout(false);
            this.ssStatus.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.pnlHead.ResumeLayout(false);
            this.splBody.Panel1.ResumeLayout(false);
            this.splBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splBody)).EndInit();
            this.splBody.ResumeLayout(false);
            this.pnlExecuteZone.ResumeLayout(false);
            this.splExecute.Panel1.ResumeLayout(false);
            this.splExecute.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splExecute)).EndInit();
            this.splExecute.ResumeLayout(false);
            this.tlpInformation.ResumeLayout(false);
            this.pnlInformationTools.ResumeLayout(false);
            this.pnlInformationTools.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msMenu;
        private System.Windows.Forms.ToolStripMenuItem tsmiView;
        private System.Windows.Forms.ToolStripMenuItem tsmiPanelPosition;
        private System.Windows.Forms.ToolStripMenuItem tsmiPositionRight;
        private System.Windows.Forms.ToolStripMenuItem tsmiPositionBottom;
        private System.Windows.Forms.StatusStrip ssStatus;
        private System.Windows.Forms.ToolStripStatusLabel tslblNull;
        private System.Windows.Forms.ToolStripStatusLabel tslblVersionTitle;
        private System.Windows.Forms.ToolStripStatusLabel tslblVersionValue;
        private System.Windows.Forms.ToolStripStatusLabel tslblReleaseDateTitle;
        private System.Windows.Forms.ToolStripStatusLabel tslblReleaseDateValue;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.SplitContainer splBody;
        private System.Windows.Forms.Panel pnlInformation;
        private System.Windows.Forms.Panel pnlExecuteZone;
        private System.Windows.Forms.ToolStripSeparator tssPanelMode;
        private System.Windows.Forms.ToolStripMenuItem tsmiDockPanel;
        private System.Windows.Forms.ToolStripMenuItem tsmiFloatPanel;
        private IniUiGenerator.UI.Controls.LineScrollRichTextBox rtxRawData;
        private System.Windows.Forms.ToolStripMenuItem tsmiFile;
        private System.Windows.Forms.ToolStripMenuItem tsmiNew;
        private System.Windows.Forms.ToolStripMenuItem tsmiOpen;
        private System.Windows.Forms.ToolStripMenuItem tsmiTools;
        private System.Windows.Forms.ToolStripMenuItem tsmiAnalysis;
        private System.Windows.Forms.ToolStripMenuItem tsmiUpdate;
        private System.Windows.Forms.SplitContainer splExecute;
        private System.Windows.Forms.ToolStripMenuItem tsmiSave;
        private System.Windows.Forms.ToolStripMenuItem tsmiSaveAs;
        private System.Windows.Forms.ToolStripSeparator tssFileExit;
        private System.Windows.Forms.ToolStripMenuItem tsmiExit;
        private System.Windows.Forms.TableLayoutPanel tlpInformation;
        private System.Windows.Forms.Panel pnlInformationTools;
        private System.Windows.Forms.Button btnCopyAll;
        private System.Windows.Forms.Button btnExportAll;
        private IniUiGenerator.UI.Controls.LineScrollRichTextBox rtxLogBox;
        private System.Windows.Forms.TextBox txtNamespace;
        private System.Windows.Forms.Label lblNamespace;
    }
}
