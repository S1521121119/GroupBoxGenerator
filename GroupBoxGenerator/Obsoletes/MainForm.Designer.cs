namespace GroupBoxGenerator
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.msMenu = new System.Windows.Forms.MenuStrip();
            this.tsmiFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiLoadScript = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSaveScript = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiView = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiLayoutSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.tssOrientation = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiLayoutHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiLayoutVertical = new System.Windows.Forms.ToolStripMenuItem();
            this.tssSubPanelMode = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiSubPanelHidden = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSubPanelDocked = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSubPanelFloating = new System.Windows.Forms.ToolStripMenuItem();
            this.tsStatus = new System.Windows.Forms.StatusStrip();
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
            this.splWorkspace = new System.Windows.Forms.SplitContainer();
            this.tlpSource = new System.Windows.Forms.TableLayoutPanel();
            this.txtTextContent = new System.Windows.Forms.TextBox();
            this.pnlSourceTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAnalysis = new System.Windows.Forms.Button();
            this.tbAnalysisResult = new System.Windows.Forms.TabControl();
            this.tpConfig = new System.Windows.Forms.TabPage();
            this.tlpConfigPage = new System.Windows.Forms.TableLayoutPanel();
            this.pnlConfigTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.tbConfigView = new System.Windows.Forms.TabControl();
            this.tpEditor = new System.Windows.Forms.TabPage();
            this.tlpConfigBody = new System.Windows.Forms.TableLayoutPanel();
            this.lblSection = new System.Windows.Forms.Label();
            this.txtSectionName = new System.Windows.Forms.TextBox();
            this.lblNamespace = new System.Windows.Forms.Label();
            this.txtNamespace = new System.Windows.Forms.TextBox();
            this.lblBaseName = new System.Windows.Forms.Label();
            this.txtBaseName = new System.Windows.Forms.TextBox();
            this.lblComment = new System.Windows.Forms.Label();
            this.txtSectionComment = new System.Windows.Forms.TextBox();
            this.tlpKeyProperty = new System.Windows.Forms.TableLayoutPanel();
            this.lstKeyList = new System.Windows.Forms.ListBox();
            this.pnlValueProperty = new System.Windows.Forms.Panel();
            this.tlpValueProperty = new System.Windows.Forms.TableLayoutPanel();
            this.lblPropKeyName = new System.Windows.Forms.Label();
            this.txtPropKeyName = new System.Windows.Forms.TextBox();
            this.lblPropName = new System.Windows.Forms.Label();
            this.txtPropName = new System.Windows.Forms.TextBox();
            this.lblPropType = new System.Windows.Forms.Label();
            this.cboPropType = new System.Windows.Forms.ComboBox();
            this.lblPropOptions = new System.Windows.Forms.Label();
            this.txtPropOptions = new System.Windows.Forms.TextBox();
            this.lblPropMin = new System.Windows.Forms.Label();
            this.txtPropMin = new System.Windows.Forms.TextBox();
            this.lblPropMax = new System.Windows.Forms.Label();
            this.txtPropMax = new System.Windows.Forms.TextBox();
            this.lblPropContent = new System.Windows.Forms.Label();
            this.pnlPropContent = new System.Windows.Forms.Panel();
            this.chkPropContent = new System.Windows.Forms.CheckBox();
            this.cboPropContent = new System.Windows.Forms.ComboBox();
            this.txtPropContent = new System.Windows.Forms.TextBox();
            this.lblPropDescription = new System.Windows.Forms.Label();
            this.txtPropDescription = new System.Windows.Forms.TextBox();
            this.lblPropVisible = new System.Windows.Forms.Label();
            this.chkPropVisible = new System.Windows.Forms.CheckBox();
            this.lblPropReadOnly = new System.Windows.Forms.Label();
            this.chkPropReadOnly = new System.Windows.Forms.CheckBox();
            this.tpScript = new System.Windows.Forms.TabPage();
            this.txtScript = new System.Windows.Forms.TextBox();
            this.tpPreview = new System.Windows.Forms.TabPage();
            this.tlpPreviewBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlPreviewTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCopy = new System.Windows.Forms.Button();
            this.pnlPreview = new System.Windows.Forms.Panel();
            this.pnlExportTools = new System.Windows.Forms.FlowLayoutPanel();
            this.btnExport = new System.Windows.Forms.Button();
            this.pnlInformation = new System.Windows.Forms.Panel();
            this.rtxLogBox = new System.Windows.Forms.RichTextBox();
            this.ttKeyInfo = new System.Windows.Forms.ToolTip(this.components);
            this.ttCopied = new System.Windows.Forms.ToolTip(this.components);
            this.msMenu.SuspendLayout();
            this.tsStatus.SuspendLayout();
            this.tlpMain.SuspendLayout();
            this.pnlHead.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splBody)).BeginInit();
            this.splBody.Panel1.SuspendLayout();
            this.splBody.Panel2.SuspendLayout();
            this.splBody.SuspendLayout();
            this.pnlExecuteZone.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splWorkspace)).BeginInit();
            this.splWorkspace.Panel1.SuspendLayout();
            this.splWorkspace.Panel2.SuspendLayout();
            this.splWorkspace.SuspendLayout();
            this.tlpSource.SuspendLayout();
            this.pnlSourceTools.SuspendLayout();
            this.tbAnalysisResult.SuspendLayout();
            this.tpConfig.SuspendLayout();
            this.tlpConfigPage.SuspendLayout();
            this.pnlConfigTools.SuspendLayout();
            this.tbConfigView.SuspendLayout();
            this.tpEditor.SuspendLayout();
            this.tlpConfigBody.SuspendLayout();
            this.tlpKeyProperty.SuspendLayout();
            this.pnlValueProperty.SuspendLayout();
            this.tlpValueProperty.SuspendLayout();
            this.pnlPropContent.SuspendLayout();
            this.tpScript.SuspendLayout();
            this.tpPreview.SuspendLayout();
            this.tlpPreviewBody.SuspendLayout();
            this.pnlPreviewTools.SuspendLayout();
            this.pnlExportTools.SuspendLayout();
            this.pnlInformation.SuspendLayout();
            this.SuspendLayout();
            // 
            // msMenu
            // 
            this.msMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiFile,
            this.tsmiView});
            this.msMenu.Location = new System.Drawing.Point(0, 0);
            this.msMenu.Name = "msMenu";
            this.msMenu.Size = new System.Drawing.Size(784, 24);
            this.msMenu.TabIndex = 2;
            this.msMenu.Text = "menuStrip1";
            // 
            // tsmiFile
            // 
            this.tsmiFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiLoadScript,
            this.tsmiSaveScript});
            this.tsmiFile.Name = "tsmiFile";
            this.tsmiFile.Size = new System.Drawing.Size(37, 20);
            this.tsmiFile.Text = "File";
            // 
            // tsmiLoadScript
            // 
            this.tsmiLoadScript.Name = "tsmiLoadScript";
            this.tsmiLoadScript.Size = new System.Drawing.Size(133, 22);
            this.tsmiLoadScript.Text = "Load Script";
            this.tsmiLoadScript.Click += new System.EventHandler(this.TsmiLoadScript_Click);
            // 
            // tsmiSaveScript
            // 
            this.tsmiSaveScript.Enabled = false;
            this.tsmiSaveScript.Name = "tsmiSaveScript";
            this.tsmiSaveScript.Size = new System.Drawing.Size(133, 22);
            this.tsmiSaveScript.Text = "Save Script";
            this.tsmiSaveScript.Click += new System.EventHandler(this.TsmiSaveScript_Click);
            // 
            // tsmiView
            // 
            this.tsmiView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiLayoutSetting});
            this.tsmiView.Name = "tsmiView";
            this.tsmiView.Size = new System.Drawing.Size(44, 20);
            this.tsmiView.Text = "View";
            // 
            // tsmiLayoutSetting
            // 
            this.tsmiLayoutSetting.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tssOrientation,
            this.tsmiLayoutHorizontal,
            this.tsmiLayoutVertical,
            this.tssSubPanelMode,
            this.tsmiSubPanelHidden,
            this.tsmiSubPanelDocked,
            this.tsmiSubPanelFloating});
            this.tsmiLayoutSetting.Name = "tsmiLayoutSetting";
            this.tsmiLayoutSetting.Size = new System.Drawing.Size(176, 22);
            this.tsmiLayoutSetting.Text = "Set Window Layout";
            // 
            // tssOrientation
            // 
            this.tssOrientation.Name = "tssOrientation";
            this.tssOrientation.Size = new System.Drawing.Size(163, 6);
            // 
            // tsmiLayoutHorizontal
            // 
            this.tsmiLayoutHorizontal.Name = "tsmiLayoutHorizontal";
            this.tsmiLayoutHorizontal.Size = new System.Drawing.Size(166, 22);
            this.tsmiLayoutHorizontal.Text = "Apply Horizontal";
            this.tsmiLayoutHorizontal.Click += new System.EventHandler(this.TsmiLayoutChange_Click);
            // 
            // tsmiLayoutVertical
            // 
            this.tsmiLayoutVertical.Checked = true;
            this.tsmiLayoutVertical.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmiLayoutVertical.Name = "tsmiLayoutVertical";
            this.tsmiLayoutVertical.Size = new System.Drawing.Size(166, 22);
            this.tsmiLayoutVertical.Text = "Apply Vertical";
            this.tsmiLayoutVertical.Click += new System.EventHandler(this.TsmiLayoutChange_Click);
            // 
            // tssSubPanelMode
            // 
            this.tssSubPanelMode.Name = "tssSubPanelMode";
            this.tssSubPanelMode.Size = new System.Drawing.Size(163, 6);
            // 
            // tsmiSubPanelHidden
            // 
            this.tsmiSubPanelHidden.Name = "tsmiSubPanelHidden";
            this.tsmiSubPanelHidden.Size = new System.Drawing.Size(166, 22);
            this.tsmiSubPanelHidden.Text = "SubPanelHidden";
            this.tsmiSubPanelHidden.Click += new System.EventHandler(this.TsmiSubPanelMode_Click);
            // 
            // tsmiSubPanelDocked
            // 
            this.tsmiSubPanelDocked.Checked = true;
            this.tsmiSubPanelDocked.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tsmiSubPanelDocked.Name = "tsmiSubPanelDocked";
            this.tsmiSubPanelDocked.Size = new System.Drawing.Size(166, 22);
            this.tsmiSubPanelDocked.Text = "SubPanelDocked";
            this.tsmiSubPanelDocked.Click += new System.EventHandler(this.TsmiSubPanelMode_Click);
            // 
            // tsmiSubPanelFloating
            // 
            this.tsmiSubPanelFloating.Name = "tsmiSubPanelFloating";
            this.tsmiSubPanelFloating.Size = new System.Drawing.Size(166, 22);
            this.tsmiSubPanelFloating.Text = "SubPanelFloating";
            this.tsmiSubPanelFloating.Click += new System.EventHandler(this.TsmiSubPanelMode_Click);
            // 
            // tsStatus
            // 
            this.tsStatus.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblNull,
            this.tslblVersionTitle,
            this.tslblVersionValue,
            this.tslblReleaseDateTitle,
            this.tslblReleaseDateValue});
            this.tsStatus.Location = new System.Drawing.Point(0, 667);
            this.tsStatus.Name = "tsStatus";
            this.tsStatus.Size = new System.Drawing.Size(784, 24);
            this.tsStatus.TabIndex = 1;
            this.tsStatus.Text = "statusStrip1";
            // 
            // tslblNull
            // 
            this.tslblNull.Name = "tslblNull";
            this.tslblNull.Size = new System.Drawing.Size(574, 19);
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
            this.tlpMain.Size = new System.Drawing.Size(784, 643);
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
            this.pnlHead.Size = new System.Drawing.Size(778, 67);
            this.pnlHead.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(98)))), ((int)(((byte)(140)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Verdana", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(778, 67);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "DEMO_FORM";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splBody
            // 
            this.splBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splBody.Location = new System.Drawing.Point(3, 76);
            this.splBody.Name = "splBody";
            this.splBody.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splBody.Panel1
            // 
            this.splBody.Panel1.Controls.Add(this.pnlExecuteZone);
            // 
            // splBody.Panel2
            // 
            this.splBody.Panel2.Controls.Add(this.pnlInformation);
            this.splBody.Size = new System.Drawing.Size(778, 564);
            this.splBody.SplitterDistance = 362;
            this.splBody.TabIndex = 1;
            // 
            // pnlExecuteZone
            // 
            this.pnlExecuteZone.Controls.Add(this.splWorkspace);
            this.pnlExecuteZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExecuteZone.Location = new System.Drawing.Point(0, 0);
            this.pnlExecuteZone.Name = "pnlExecuteZone";
            this.pnlExecuteZone.Size = new System.Drawing.Size(778, 362);
            this.pnlExecuteZone.TabIndex = 0;
            // 
            // splWorkspace
            // 
            this.splWorkspace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splWorkspace.Location = new System.Drawing.Point(0, 0);
            this.splWorkspace.Name = "splWorkspace";
            // 
            // splWorkspace.Panel1
            // 
            this.splWorkspace.Panel1.Controls.Add(this.tlpSource);
            // 
            // splWorkspace.Panel2
            // 
            this.splWorkspace.Panel2.Controls.Add(this.tbAnalysisResult);
            this.splWorkspace.Size = new System.Drawing.Size(778, 362);
            this.splWorkspace.SplitterDistance = 326;
            this.splWorkspace.TabIndex = 3;
            // 
            // tlpSource
            // 
            this.tlpSource.ColumnCount = 1;
            this.tlpSource.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSource.Controls.Add(this.txtTextContent, 0, 1);
            this.tlpSource.Controls.Add(this.pnlSourceTools, 0, 0);
            this.tlpSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpSource.Location = new System.Drawing.Point(0, 0);
            this.tlpSource.Name = "tlpSource";
            this.tlpSource.RowCount = 2;
            this.tlpSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSource.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tlpSource.Size = new System.Drawing.Size(326, 362);
            this.tlpSource.TabIndex = 4;
            // 
            // txtTextContent
            // 
            this.txtTextContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTextContent.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTextContent.Location = new System.Drawing.Point(3, 38);
            this.txtTextContent.Multiline = true;
            this.txtTextContent.Name = "txtTextContent";
            this.txtTextContent.Size = new System.Drawing.Size(320, 321);
            this.txtTextContent.TabIndex = 0;
            this.txtTextContent.TextChanged += new System.EventHandler(this.ChangeTracking_TextChanged);
            // 
            // pnlSourceTools
            // 
            this.pnlSourceTools.Controls.Add(this.btnAnalysis);
            this.pnlSourceTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSourceTools.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlSourceTools.Location = new System.Drawing.Point(3, 3);
            this.pnlSourceTools.Name = "pnlSourceTools";
            this.pnlSourceTools.Size = new System.Drawing.Size(320, 29);
            this.pnlSourceTools.TabIndex = 5;
            // 
            // btnAnalysis
            // 
            this.btnAnalysis.Location = new System.Drawing.Point(3, 3);
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.Size = new System.Drawing.Size(75, 23);
            this.btnAnalysis.TabIndex = 1;
            this.btnAnalysis.Text = "Analysis";
            this.btnAnalysis.UseVisualStyleBackColor = true;
            this.btnAnalysis.Click += new System.EventHandler(this.BtnAnalysis_Click);
            // 
            // tbAnalysisResult
            // 
            this.tbAnalysisResult.Controls.Add(this.tpConfig);
            this.tbAnalysisResult.Controls.Add(this.tpPreview);
            this.tbAnalysisResult.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbAnalysisResult.Location = new System.Drawing.Point(0, 0);
            this.tbAnalysisResult.Name = "tbAnalysisResult";
            this.tbAnalysisResult.SelectedIndex = 0;
            this.tbAnalysisResult.Size = new System.Drawing.Size(448, 362);
            this.tbAnalysisResult.TabIndex = 3;
            // 
            // tpConfig
            // 
            this.tpConfig.Controls.Add(this.tlpConfigPage);
            this.tpConfig.Location = new System.Drawing.Point(4, 22);
            this.tpConfig.Name = "tpConfig";
            this.tpConfig.Padding = new System.Windows.Forms.Padding(3);
            this.tpConfig.Size = new System.Drawing.Size(440, 336);
            this.tpConfig.TabIndex = 0;
            this.tpConfig.Text = "Config";
            this.tpConfig.UseVisualStyleBackColor = true;
            // 
            // tlpConfigPage
            // 
            this.tlpConfigPage.ColumnCount = 1;
            this.tlpConfigPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfigPage.Controls.Add(this.pnlConfigTools, 0, 0);
            this.tlpConfigPage.Controls.Add(this.tbConfigView, 0, 0);
            this.tlpConfigPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpConfigPage.Location = new System.Drawing.Point(3, 3);
            this.tlpConfigPage.Name = "tlpConfigPage";
            this.tlpConfigPage.RowCount = 2;
            this.tlpConfigPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfigPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpConfigPage.Size = new System.Drawing.Size(434, 330);
            this.tlpConfigPage.TabIndex = 4;
            // 
            // pnlConfigTools
            // 
            this.pnlConfigTools.Controls.Add(this.btnUpdate);
            this.pnlConfigTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConfigTools.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlConfigTools.Location = new System.Drawing.Point(3, 298);
            this.pnlConfigTools.Name = "pnlConfigTools";
            this.pnlConfigTools.Size = new System.Drawing.Size(428, 29);
            this.pnlConfigTools.TabIndex = 6;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(350, 3);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(75, 23);
            this.btnUpdate.TabIndex = 3;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpdateContent_Click);
            // 
            // tbConfigView
            // 
            this.tbConfigView.Controls.Add(this.tpEditor);
            this.tbConfigView.Controls.Add(this.tpScript);
            this.tbConfigView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbConfigView.Location = new System.Drawing.Point(3, 3);
            this.tbConfigView.Name = "tbConfigView";
            this.tbConfigView.SelectedIndex = 0;
            this.tbConfigView.Size = new System.Drawing.Size(428, 289);
            this.tbConfigView.TabIndex = 3;
            // 
            // tpEditor
            // 
            this.tpEditor.Controls.Add(this.tlpConfigBody);
            this.tpEditor.Location = new System.Drawing.Point(4, 22);
            this.tpEditor.Name = "tpEditor";
            this.tpEditor.Padding = new System.Windows.Forms.Padding(3);
            this.tpEditor.Size = new System.Drawing.Size(420, 263);
            this.tpEditor.TabIndex = 0;
            this.tpEditor.Text = "Editor";
            this.tpEditor.UseVisualStyleBackColor = true;
            // 
            // tlpConfigBody
            // 
            this.tlpConfigBody.ColumnCount = 2;
            this.tlpConfigBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpConfigBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfigBody.Controls.Add(this.lblSection, 0, 0);
            this.tlpConfigBody.Controls.Add(this.txtSectionName, 1, 0);
            this.tlpConfigBody.Controls.Add(this.lblNamespace, 0, 1);
            this.tlpConfigBody.Controls.Add(this.txtNamespace, 1, 1);
            this.tlpConfigBody.Controls.Add(this.lblBaseName, 0, 2);
            this.tlpConfigBody.Controls.Add(this.txtBaseName, 1, 2);
            this.tlpConfigBody.Controls.Add(this.lblComment, 0, 3);
            this.tlpConfigBody.Controls.Add(this.txtSectionComment, 1, 3);
            this.tlpConfigBody.Controls.Add(this.tlpKeyProperty, 0, 4);
            this.tlpConfigBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpConfigBody.Location = new System.Drawing.Point(3, 3);
            this.tlpConfigBody.Name = "tlpConfigBody";
            this.tlpConfigBody.RowCount = 5;
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfigBody.Size = new System.Drawing.Size(414, 257);
            this.tlpConfigBody.TabIndex = 2;
            // 
            // lblSection
            // 
            this.lblSection.AutoSize = true;
            this.lblSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSection.Location = new System.Drawing.Point(3, 0);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(72, 28);
            this.lblSection.TabIndex = 0;
            this.lblSection.Text = "Section";
            this.lblSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSectionName
            // 
            this.txtSectionName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSectionName.Location = new System.Drawing.Point(81, 3);
            this.txtSectionName.Name = "txtSectionName";
            this.txtSectionName.ReadOnly = true;
            this.txtSectionName.Size = new System.Drawing.Size(330, 22);
            this.txtSectionName.TabIndex = 2;
            // 
            // lblNamespace
            // 
            this.lblNamespace.AutoSize = true;
            this.lblNamespace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNamespace.Location = new System.Drawing.Point(3, 28);
            this.lblNamespace.Name = "lblNamespace";
            this.lblNamespace.Size = new System.Drawing.Size(72, 28);
            this.lblNamespace.TabIndex = 2;
            this.lblNamespace.Text = "Namespace";
            this.lblNamespace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNamespace
            // 
            this.txtNamespace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNamespace.Location = new System.Drawing.Point(81, 31);
            this.txtNamespace.Name = "txtNamespace";
            this.txtNamespace.Size = new System.Drawing.Size(330, 22);
            this.txtNamespace.TabIndex = 3;
            this.txtNamespace.TextChanged += new System.EventHandler(this.ChangeTracking_TextChanged);
            // 
            // lblBaseName
            // 
            this.lblBaseName.AutoSize = true;
            this.lblBaseName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaseName.Location = new System.Drawing.Point(3, 56);
            this.lblBaseName.Name = "lblBaseName";
            this.lblBaseName.Size = new System.Drawing.Size(72, 28);
            this.lblBaseName.TabIndex = 4;
            this.lblBaseName.Text = "BaseName";
            this.lblBaseName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtBaseName
            // 
            this.txtBaseName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBaseName.Location = new System.Drawing.Point(81, 59);
            this.txtBaseName.Name = "txtBaseName";
            this.txtBaseName.Size = new System.Drawing.Size(330, 22);
            this.txtBaseName.TabIndex = 5;
            this.txtBaseName.TextChanged += new System.EventHandler(this.ChangeTracking_TextChanged);
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblComment.Location = new System.Drawing.Point(3, 84);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(72, 64);
            this.lblComment.TabIndex = 6;
            this.lblComment.Text = "Comment";
            this.lblComment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSectionComment
            // 
            this.txtSectionComment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSectionComment.Location = new System.Drawing.Point(81, 87);
            this.txtSectionComment.Multiline = true;
            this.txtSectionComment.Name = "txtSectionComment";
            this.txtSectionComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSectionComment.Size = new System.Drawing.Size(330, 58);
            this.txtSectionComment.TabIndex = 3;
            this.txtSectionComment.TextChanged += new System.EventHandler(this.TxtSectionComment_TextChanged);
            // 
            // tlpKeyProperty
            // 
            this.tlpKeyProperty.ColumnCount = 2;
            this.tlpConfigBody.SetColumnSpan(this.tlpKeyProperty, 2);
            this.tlpKeyProperty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpKeyProperty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpKeyProperty.Controls.Add(this.lstKeyList, 0, 0);
            this.tlpKeyProperty.Controls.Add(this.pnlValueProperty, 1, 0);
            this.tlpKeyProperty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKeyProperty.Location = new System.Drawing.Point(0, 148);
            this.tlpKeyProperty.Margin = new System.Windows.Forms.Padding(0);
            this.tlpKeyProperty.Name = "tlpKeyProperty";
            this.tlpKeyProperty.RowCount = 1;
            this.tlpKeyProperty.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKeyProperty.Size = new System.Drawing.Size(414, 109);
            this.tlpKeyProperty.TabIndex = 8;
            // 
            // lstKeyList
            // 
            this.lstKeyList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstKeyList.FormattingEnabled = true;
            this.lstKeyList.ItemHeight = 12;
            this.lstKeyList.Location = new System.Drawing.Point(3, 3);
            this.lstKeyList.Name = "lstKeyList";
            this.lstKeyList.Size = new System.Drawing.Size(126, 103);
            this.lstKeyList.TabIndex = 1;
            this.lstKeyList.SelectedIndexChanged += new System.EventHandler(this.LstKeyList_SelectedIndexChanged);
            // 
            // pnlValueProperty
            // 
            this.pnlValueProperty.AutoScroll = true;
            this.pnlValueProperty.Controls.Add(this.tlpValueProperty);
            this.pnlValueProperty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlValueProperty.Location = new System.Drawing.Point(135, 3);
            this.pnlValueProperty.Name = "pnlValueProperty";
            this.pnlValueProperty.Size = new System.Drawing.Size(276, 103);
            this.pnlValueProperty.TabIndex = 2;
            // 
            // tlpValueProperty
            // 
            this.tlpValueProperty.AutoSize = true;
            this.tlpValueProperty.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tlpValueProperty.ColumnCount = 2;
            this.tlpValueProperty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tlpValueProperty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpValueProperty.Controls.Add(this.lblPropKeyName, 0, 0);
            this.tlpValueProperty.Controls.Add(this.txtPropKeyName, 1, 0);
            this.tlpValueProperty.Controls.Add(this.lblPropName, 0, 1);
            this.tlpValueProperty.Controls.Add(this.txtPropName, 1, 1);
            this.tlpValueProperty.Controls.Add(this.lblPropType, 0, 2);
            this.tlpValueProperty.Controls.Add(this.cboPropType, 1, 2);
            this.tlpValueProperty.Controls.Add(this.lblPropOptions, 0, 3);
            this.tlpValueProperty.Controls.Add(this.txtPropOptions, 1, 3);
            this.tlpValueProperty.Controls.Add(this.lblPropMin, 0, 4);
            this.tlpValueProperty.Controls.Add(this.txtPropMin, 1, 4);
            this.tlpValueProperty.Controls.Add(this.lblPropMax, 0, 5);
            this.tlpValueProperty.Controls.Add(this.txtPropMax, 1, 5);
            this.tlpValueProperty.Controls.Add(this.lblPropContent, 0, 6);
            this.tlpValueProperty.Controls.Add(this.pnlPropContent, 1, 6);
            this.tlpValueProperty.Controls.Add(this.lblPropDescription, 0, 7);
            this.tlpValueProperty.Controls.Add(this.txtPropDescription, 1, 7);
            this.tlpValueProperty.Controls.Add(this.lblPropVisible, 0, 8);
            this.tlpValueProperty.Controls.Add(this.chkPropVisible, 1, 8);
            this.tlpValueProperty.Controls.Add(this.lblPropReadOnly, 0, 9);
            this.tlpValueProperty.Controls.Add(this.chkPropReadOnly, 1, 9);
            this.tlpValueProperty.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpValueProperty.Location = new System.Drawing.Point(0, 0);
            this.tlpValueProperty.Name = "tlpValueProperty";
            this.tlpValueProperty.RowCount = 10;
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpValueProperty.Size = new System.Drawing.Size(259, 306);
            this.tlpValueProperty.TabIndex = 0;
            // 
            // lblPropKeyName
            // 
            this.lblPropKeyName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropKeyName.AutoSize = true;
            this.lblPropKeyName.Location = new System.Drawing.Point(3, 8);
            this.lblPropKeyName.Name = "lblPropKeyName";
            this.lblPropKeyName.Size = new System.Drawing.Size(51, 12);
            this.lblPropKeyName.TabIndex = 0;
            this.lblPropKeyName.Text = "KeyName";
            // 
            // txtPropKeyName
            // 
            this.txtPropKeyName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPropKeyName.Location = new System.Drawing.Point(67, 3);
            this.txtPropKeyName.Name = "txtPropKeyName";
            this.txtPropKeyName.ReadOnly = true;
            this.txtPropKeyName.Size = new System.Drawing.Size(189, 22);
            this.txtPropKeyName.TabIndex = 1;
            this.txtPropKeyName.TabStop = false;
            // 
            // lblPropName
            // 
            this.lblPropName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropName.AutoSize = true;
            this.lblPropName.Location = new System.Drawing.Point(3, 36);
            this.lblPropName.Name = "lblPropName";
            this.lblPropName.Size = new System.Drawing.Size(32, 12);
            this.lblPropName.TabIndex = 2;
            this.lblPropName.Text = "Name";
            // 
            // txtPropName
            // 
            this.txtPropName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPropName.Location = new System.Drawing.Point(67, 31);
            this.txtPropName.Name = "txtPropName";
            this.txtPropName.Size = new System.Drawing.Size(189, 22);
            this.txtPropName.TabIndex = 3;
            this.txtPropName.TextChanged += new System.EventHandler(this.PropertyText_TextChanged);
            // 
            // lblPropType
            // 
            this.lblPropType.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropType.AutoSize = true;
            this.lblPropType.Location = new System.Drawing.Point(3, 63);
            this.lblPropType.Name = "lblPropType";
            this.lblPropType.Size = new System.Drawing.Size(29, 12);
            this.lblPropType.TabIndex = 4;
            this.lblPropType.Text = "Type";
            // 
            // cboPropType
            // 
            this.cboPropType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPropType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPropType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboPropType.FormattingEnabled = true;
            this.cboPropType.Location = new System.Drawing.Point(67, 59);
            this.cboPropType.Name = "cboPropType";
            this.cboPropType.Size = new System.Drawing.Size(189, 20);
            this.cboPropType.TabIndex = 5;
            this.cboPropType.SelectedIndexChanged += new System.EventHandler(this.CboPropType_SelectedIndexChanged);
            // 
            // lblPropOptions
            // 
            this.lblPropOptions.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropOptions.AutoSize = true;
            this.lblPropOptions.Location = new System.Drawing.Point(3, 90);
            this.lblPropOptions.Name = "lblPropOptions";
            this.lblPropOptions.Size = new System.Drawing.Size(41, 12);
            this.lblPropOptions.TabIndex = 6;
            this.lblPropOptions.Text = "Options";
            // 
            // txtPropOptions
            // 
            this.txtPropOptions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPropOptions.Location = new System.Drawing.Point(67, 85);
            this.txtPropOptions.Name = "txtPropOptions";
            this.txtPropOptions.Size = new System.Drawing.Size(189, 22);
            this.txtPropOptions.TabIndex = 7;
            this.txtPropOptions.TextChanged += new System.EventHandler(this.PropertyText_TextChanged);
            this.txtPropOptions.Leave += new System.EventHandler(this.PropertyEditor_Leave);
            // 
            // lblPropMin
            // 
            this.lblPropMin.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropMin.AutoSize = true;
            this.lblPropMin.Location = new System.Drawing.Point(3, 118);
            this.lblPropMin.Name = "lblPropMin";
            this.lblPropMin.Size = new System.Drawing.Size(24, 12);
            this.lblPropMin.TabIndex = 8;
            this.lblPropMin.Text = "Min";
            // 
            // txtPropMin
            // 
            this.txtPropMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPropMin.Location = new System.Drawing.Point(67, 113);
            this.txtPropMin.Name = "txtPropMin";
            this.txtPropMin.Size = new System.Drawing.Size(189, 22);
            this.txtPropMin.TabIndex = 9;
            this.txtPropMin.TextChanged += new System.EventHandler(this.PropertyText_TextChanged);
            this.txtPropMin.Leave += new System.EventHandler(this.PropertyEditor_Leave);
            // 
            // lblPropMax
            // 
            this.lblPropMax.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropMax.AutoSize = true;
            this.lblPropMax.Location = new System.Drawing.Point(3, 146);
            this.lblPropMax.Name = "lblPropMax";
            this.lblPropMax.Size = new System.Drawing.Size(26, 12);
            this.lblPropMax.TabIndex = 10;
            this.lblPropMax.Text = "Max";
            // 
            // txtPropMax
            // 
            this.txtPropMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPropMax.Location = new System.Drawing.Point(67, 141);
            this.txtPropMax.Name = "txtPropMax";
            this.txtPropMax.Size = new System.Drawing.Size(189, 22);
            this.txtPropMax.TabIndex = 11;
            this.txtPropMax.TextChanged += new System.EventHandler(this.PropertyText_TextChanged);
            this.txtPropMax.Leave += new System.EventHandler(this.PropertyEditor_Leave);
            // 
            // lblPropContent
            // 
            this.lblPropContent.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropContent.AutoSize = true;
            this.lblPropContent.Location = new System.Drawing.Point(3, 174);
            this.lblPropContent.Name = "lblPropContent";
            this.lblPropContent.Size = new System.Drawing.Size(42, 12);
            this.lblPropContent.TabIndex = 12;
            this.lblPropContent.Text = "Content";
            // 
            // pnlPropContent
            // 
            this.pnlPropContent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPropContent.Controls.Add(this.chkPropContent);
            this.pnlPropContent.Controls.Add(this.cboPropContent);
            this.pnlPropContent.Controls.Add(this.txtPropContent);
            this.pnlPropContent.Location = new System.Drawing.Point(67, 169);
            this.pnlPropContent.Name = "pnlPropContent";
            this.pnlPropContent.Size = new System.Drawing.Size(189, 22);
            this.pnlPropContent.TabIndex = 13;
            // 
            // chkPropContent
            // 
            this.chkPropContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPropContent.Location = new System.Drawing.Point(0, 0);
            this.chkPropContent.Name = "chkPropContent";
            this.chkPropContent.Size = new System.Drawing.Size(189, 22);
            this.chkPropContent.TabIndex = 2;
            this.chkPropContent.UseVisualStyleBackColor = true;
            this.chkPropContent.Visible = false;
            this.chkPropContent.CheckedChanged += new System.EventHandler(this.PropertyCheck_CheckedChanged);
            // 
            // cboPropContent
            // 
            this.cboPropContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboPropContent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPropContent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboPropContent.FormattingEnabled = true;
            this.cboPropContent.Location = new System.Drawing.Point(0, 0);
            this.cboPropContent.Name = "cboPropContent";
            this.cboPropContent.Size = new System.Drawing.Size(189, 20);
            this.cboPropContent.TabIndex = 1;
            this.cboPropContent.Visible = false;
            this.cboPropContent.SelectedIndexChanged += new System.EventHandler(this.CboPropContent_SelectedIndexChanged);
            this.cboPropContent.Leave += new System.EventHandler(this.PropertyEditor_Leave);
            // 
            // txtPropContent
            // 
            this.txtPropContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPropContent.Location = new System.Drawing.Point(0, 0);
            this.txtPropContent.Name = "txtPropContent";
            this.txtPropContent.Size = new System.Drawing.Size(189, 22);
            this.txtPropContent.TabIndex = 0;
            this.txtPropContent.TextChanged += new System.EventHandler(this.PropertyText_TextChanged);
            this.txtPropContent.Leave += new System.EventHandler(this.PropertyEditor_Leave);
            // 
            // lblPropDescription
            // 
            this.lblPropDescription.AutoSize = true;
            this.lblPropDescription.Location = new System.Drawing.Point(3, 200);
            this.lblPropDescription.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            this.lblPropDescription.Name = "lblPropDescription";
            this.lblPropDescription.Size = new System.Drawing.Size(58, 12);
            this.lblPropDescription.TabIndex = 14;
            this.lblPropDescription.Text = "Description";
            // 
            // txtPropDescription
            // 
            this.txtPropDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPropDescription.Location = new System.Drawing.Point(67, 197);
            this.txtPropDescription.Multiline = true;
            this.txtPropDescription.Name = "txtPropDescription";
            this.txtPropDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtPropDescription.Size = new System.Drawing.Size(189, 66);
            this.txtPropDescription.TabIndex = 15;
            this.txtPropDescription.TextChanged += new System.EventHandler(this.PropertyText_TextChanged);
            // 
            // lblPropVisible
            // 
            this.lblPropVisible.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropVisible.AutoSize = true;
            this.lblPropVisible.Location = new System.Drawing.Point(3, 270);
            this.lblPropVisible.Name = "lblPropVisible";
            this.lblPropVisible.Size = new System.Drawing.Size(37, 12);
            this.lblPropVisible.TabIndex = 16;
            this.lblPropVisible.Text = "Visible";
            // 
            // chkPropVisible
            // 
            this.chkPropVisible.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkPropVisible.AutoSize = true;
            this.chkPropVisible.Location = new System.Drawing.Point(67, 269);
            this.chkPropVisible.Name = "chkPropVisible";
            this.chkPropVisible.Size = new System.Drawing.Size(15, 14);
            this.chkPropVisible.TabIndex = 17;
            this.chkPropVisible.UseVisualStyleBackColor = true;
            this.chkPropVisible.CheckedChanged += new System.EventHandler(this.PropertyCheck_CheckedChanged);
            // 
            // lblPropReadOnly
            // 
            this.lblPropReadOnly.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPropReadOnly.AutoSize = true;
            this.lblPropReadOnly.Location = new System.Drawing.Point(3, 290);
            this.lblPropReadOnly.Name = "lblPropReadOnly";
            this.lblPropReadOnly.Size = new System.Drawing.Size(52, 12);
            this.lblPropReadOnly.TabIndex = 18;
            this.lblPropReadOnly.Text = "ReadOnly";
            // 
            // chkPropReadOnly
            // 
            this.chkPropReadOnly.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkPropReadOnly.AutoSize = true;
            this.chkPropReadOnly.Location = new System.Drawing.Point(67, 289);
            this.chkPropReadOnly.Name = "chkPropReadOnly";
            this.chkPropReadOnly.Size = new System.Drawing.Size(15, 14);
            this.chkPropReadOnly.TabIndex = 19;
            this.chkPropReadOnly.UseVisualStyleBackColor = true;
            this.chkPropReadOnly.CheckedChanged += new System.EventHandler(this.PropertyCheck_CheckedChanged);
            // 
            // tpScript
            // 
            this.tpScript.Controls.Add(this.txtScript);
            this.tpScript.Location = new System.Drawing.Point(4, 22);
            this.tpScript.Name = "tpScript";
            this.tpScript.Padding = new System.Windows.Forms.Padding(3);
            this.tpScript.Size = new System.Drawing.Size(420, 263);
            this.tpScript.TabIndex = 1;
            this.tpScript.Text = "Script";
            this.tpScript.UseVisualStyleBackColor = true;
            // 
            // txtScript
            // 
            this.txtScript.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScript.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtScript.Location = new System.Drawing.Point(3, 3);
            this.txtScript.Multiline = true;
            this.txtScript.Name = "txtScript";
            this.txtScript.ReadOnly = true;
            this.txtScript.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtScript.Size = new System.Drawing.Size(414, 257);
            this.txtScript.TabIndex = 2;
            this.txtScript.WordWrap = false;
            // 
            // tpPreview
            // 
            this.tpPreview.Controls.Add(this.tlpPreviewBody);
            this.tpPreview.Location = new System.Drawing.Point(4, 22);
            this.tpPreview.Name = "tpPreview";
            this.tpPreview.Padding = new System.Windows.Forms.Padding(3);
            this.tpPreview.Size = new System.Drawing.Size(440, 336);
            this.tpPreview.TabIndex = 1;
            this.tpPreview.Text = "Preview";
            this.tpPreview.UseVisualStyleBackColor = true;
            // 
            // tlpPreviewBody
            // 
            this.tlpPreviewBody.ColumnCount = 2;
            this.tlpPreviewBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPreviewBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPreviewBody.Controls.Add(this.pnlPreviewTools, 0, 0);
            this.tlpPreviewBody.Controls.Add(this.pnlPreview, 0, 1);
            this.tlpPreviewBody.Controls.Add(this.pnlExportTools, 1, 0);
            this.tlpPreviewBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPreviewBody.Location = new System.Drawing.Point(3, 3);
            this.tlpPreviewBody.Name = "tlpPreviewBody";
            this.tlpPreviewBody.RowCount = 2;
            this.tlpPreviewBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tlpPreviewBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPreviewBody.Size = new System.Drawing.Size(434, 330);
            this.tlpPreviewBody.TabIndex = 0;
            // 
            // pnlPreviewTools
            // 
            this.pnlPreviewTools.Controls.Add(this.btnCopy);
            this.pnlPreviewTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreviewTools.Location = new System.Drawing.Point(3, 3);
            this.pnlPreviewTools.Name = "pnlPreviewTools";
            this.pnlPreviewTools.Size = new System.Drawing.Size(211, 29);
            this.pnlPreviewTools.TabIndex = 3;
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(3, 3);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(75, 23);
            this.btnCopy.TabIndex = 2;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.BtnCopy_Click);
            // 
            // pnlPreview
            // 
            this.pnlPreview.AutoScroll = true;
            this.tlpPreviewBody.SetColumnSpan(this.pnlPreview, 2);
            this.pnlPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreview.Location = new System.Drawing.Point(3, 38);
            this.pnlPreview.Name = "pnlPreview";
            this.pnlPreview.Size = new System.Drawing.Size(428, 289);
            this.pnlPreview.TabIndex = 4;
            // 
            // pnlExportTools
            // 
            this.pnlExportTools.Controls.Add(this.btnExport);
            this.pnlExportTools.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlExportTools.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.pnlExportTools.Location = new System.Drawing.Point(220, 3);
            this.pnlExportTools.Name = "pnlExportTools";
            this.pnlExportTools.Size = new System.Drawing.Size(211, 29);
            this.pnlExportTools.TabIndex = 5;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(133, 3);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(75, 23);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            // 
            // pnlInformation
            // 
            this.pnlInformation.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlInformation.Controls.Add(this.rtxLogBox);
            this.pnlInformation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInformation.Location = new System.Drawing.Point(0, 0);
            this.pnlInformation.Name = "pnlInformation";
            this.pnlInformation.Size = new System.Drawing.Size(778, 198);
            this.pnlInformation.TabIndex = 0;
            // 
            // rtxLogBox
            // 
            this.rtxLogBox.BackColor = System.Drawing.SystemColors.Control;
            this.rtxLogBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtxLogBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtxLogBox.Location = new System.Drawing.Point(0, 0);
            this.rtxLogBox.Name = "rtxLogBox";
            this.rtxLogBox.ReadOnly = true;
            this.rtxLogBox.Size = new System.Drawing.Size(778, 198);
            this.rtxLogBox.TabIndex = 0;
            this.rtxLogBox.Text = "";
            // 
            // ttCopied
            // 
            this.ttCopied.IsBalloon = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 691);
            this.Controls.Add(this.tlpMain);
            this.Controls.Add(this.tsStatus);
            this.Controls.Add(this.msMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.msMenu.ResumeLayout(false);
            this.msMenu.PerformLayout();
            this.tsStatus.ResumeLayout(false);
            this.tsStatus.PerformLayout();
            this.tlpMain.ResumeLayout(false);
            this.pnlHead.ResumeLayout(false);
            this.splBody.Panel1.ResumeLayout(false);
            this.splBody.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splBody)).EndInit();
            this.splBody.ResumeLayout(false);
            this.pnlExecuteZone.ResumeLayout(false);
            this.splWorkspace.Panel1.ResumeLayout(false);
            this.splWorkspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splWorkspace)).EndInit();
            this.splWorkspace.ResumeLayout(false);
            this.tlpSource.ResumeLayout(false);
            this.tlpSource.PerformLayout();
            this.pnlSourceTools.ResumeLayout(false);
            this.tbAnalysisResult.ResumeLayout(false);
            this.tpConfig.ResumeLayout(false);
            this.tlpConfigPage.ResumeLayout(false);
            this.pnlConfigTools.ResumeLayout(false);
            this.tbConfigView.ResumeLayout(false);
            this.tpEditor.ResumeLayout(false);
            this.tlpConfigBody.ResumeLayout(false);
            this.tlpConfigBody.PerformLayout();
            this.tlpKeyProperty.ResumeLayout(false);
            this.pnlValueProperty.ResumeLayout(false);
            this.pnlValueProperty.PerformLayout();
            this.tlpValueProperty.ResumeLayout(false);
            this.tlpValueProperty.PerformLayout();
            this.pnlPropContent.ResumeLayout(false);
            this.pnlPropContent.PerformLayout();
            this.tpScript.ResumeLayout(false);
            this.tpScript.PerformLayout();
            this.tpPreview.ResumeLayout(false);
            this.tlpPreviewBody.ResumeLayout(false);
            this.pnlPreviewTools.ResumeLayout(false);
            this.pnlExportTools.ResumeLayout(false);
            this.pnlInformation.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msMenu;
        private System.Windows.Forms.ToolStripMenuItem tsmiView;
        private System.Windows.Forms.ToolStripMenuItem tsmiLayoutSetting;
        private System.Windows.Forms.ToolStripSeparator tssOrientation;
        private System.Windows.Forms.ToolStripMenuItem tsmiLayoutHorizontal;
        private System.Windows.Forms.ToolStripMenuItem tsmiLayoutVertical;
        private System.Windows.Forms.StatusStrip tsStatus;
        private System.Windows.Forms.ToolStripStatusLabel tslblNull;
        private System.Windows.Forms.ToolStripStatusLabel tslblVersionTitle;
        private System.Windows.Forms.ToolStripStatusLabel tslblVersionValue;
        private System.Windows.Forms.ToolStripStatusLabel tslblReleaseDateTitle;
        private System.Windows.Forms.ToolStripStatusLabel tslblReleaseDateValue;
        private System.Windows.Forms.TableLayoutPanel tlpMain;
        private System.Windows.Forms.Panel pnlHead;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.SplitContainer splBody;
        private System.Windows.Forms.Panel pnlExecuteZone;
        private System.Windows.Forms.ToolStripSeparator tssSubPanelMode;
        private System.Windows.Forms.ToolStripMenuItem tsmiSubPanelHidden;
        private System.Windows.Forms.ToolStripMenuItem tsmiSubPanelDocked;
        private System.Windows.Forms.ToolStripMenuItem tsmiSubPanelFloating;
        private System.Windows.Forms.TextBox txtTextContent;
        private System.Windows.Forms.Button btnAnalysis;
        private System.Windows.Forms.SplitContainer splWorkspace;
        private System.Windows.Forms.TableLayoutPanel tlpSource;
        private System.Windows.Forms.FlowLayoutPanel pnlSourceTools;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.ToolTip ttKeyInfo;
        private System.Windows.Forms.ToolTip ttCopied;
        private System.Windows.Forms.ToolStripMenuItem tsmiFile;
        private System.Windows.Forms.ToolStripMenuItem tsmiLoadScript;
        private System.Windows.Forms.ToolStripMenuItem tsmiSaveScript;
        private System.Windows.Forms.TabControl tbAnalysisResult;
        private System.Windows.Forms.TabPage tpConfig;
        private System.Windows.Forms.TabControl tbConfigView;
        private System.Windows.Forms.TabPage tpEditor;
        private System.Windows.Forms.TableLayoutPanel tlpConfigBody;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.TextBox txtSectionName;
        private System.Windows.Forms.Label lblNamespace;
        private System.Windows.Forms.TextBox txtNamespace;
        private System.Windows.Forms.Label lblBaseName;
        private System.Windows.Forms.TextBox txtBaseName;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.TextBox txtSectionComment;
        private System.Windows.Forms.TableLayoutPanel tlpKeyProperty;
        private System.Windows.Forms.ListBox lstKeyList;
        private System.Windows.Forms.Panel pnlValueProperty;
        private System.Windows.Forms.TableLayoutPanel tlpValueProperty;
        private System.Windows.Forms.Label lblPropKeyName;
        private System.Windows.Forms.TextBox txtPropKeyName;
        private System.Windows.Forms.Label lblPropName;
        private System.Windows.Forms.TextBox txtPropName;
        private System.Windows.Forms.Label lblPropType;
        private System.Windows.Forms.ComboBox cboPropType;
        private System.Windows.Forms.Label lblPropOptions;
        private System.Windows.Forms.TextBox txtPropOptions;
        private System.Windows.Forms.Label lblPropMin;
        private System.Windows.Forms.TextBox txtPropMin;
        private System.Windows.Forms.Label lblPropMax;
        private System.Windows.Forms.TextBox txtPropMax;
        private System.Windows.Forms.Label lblPropContent;
        private System.Windows.Forms.Panel pnlPropContent;
        private System.Windows.Forms.TextBox txtPropContent;
        private System.Windows.Forms.ComboBox cboPropContent;
        private System.Windows.Forms.CheckBox chkPropContent;
        private System.Windows.Forms.Label lblPropDescription;
        private System.Windows.Forms.TextBox txtPropDescription;
        private System.Windows.Forms.Label lblPropVisible;
        private System.Windows.Forms.CheckBox chkPropVisible;
        private System.Windows.Forms.Label lblPropReadOnly;
        private System.Windows.Forms.CheckBox chkPropReadOnly;
        private System.Windows.Forms.TabPage tpScript;
        private System.Windows.Forms.TextBox txtScript;
        private System.Windows.Forms.TabPage tpPreview;
        private System.Windows.Forms.TableLayoutPanel tlpPreviewBody;
        private System.Windows.Forms.FlowLayoutPanel pnlPreviewTools;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Panel pnlPreview;
        private System.Windows.Forms.TableLayoutPanel tlpConfigPage;
        private System.Windows.Forms.FlowLayoutPanel pnlConfigTools;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Panel pnlInformation;
        private System.Windows.Forms.RichTextBox rtxLogBox;
        private System.Windows.Forms.FlowLayoutPanel pnlExportTools;
    }
}

