namespace IniUiGenerator.UI.Controls
{
    partial class SectionSetting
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tipKeyInfo = new System.Windows.Forms.ToolTip(this.components);
            this.tabConfigView = new System.Windows.Forms.TabControl();
            this.tpgEditor = new System.Windows.Forms.TabPage();
            this.splSection = new System.Windows.Forms.SplitContainer();
            this.tlpConfigBody = new System.Windows.Forms.TableLayoutPanel();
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
            this.cmbPropType = new System.Windows.Forms.ComboBox();
            this.lblPropOptions = new System.Windows.Forms.Label();
            this.txtPropOptions = new System.Windows.Forms.TextBox();
            this.lblPropMin = new System.Windows.Forms.Label();
            this.txtPropMin = new System.Windows.Forms.TextBox();
            this.lblPropMax = new System.Windows.Forms.Label();
            this.txtPropMax = new System.Windows.Forms.TextBox();
            this.lblPropContent = new System.Windows.Forms.Label();
            this.pnlPropContent = new System.Windows.Forms.Panel();
            this.chkPropContent = new System.Windows.Forms.CheckBox();
            this.cmbPropContent = new System.Windows.Forms.ComboBox();
            this.txtPropContent = new System.Windows.Forms.TextBox();
            this.lblPropDescription = new System.Windows.Forms.Label();
            this.txtPropDescription = new System.Windows.Forms.TextBox();
            this.lblPropVisible = new System.Windows.Forms.Label();
            this.chkPropVisible = new System.Windows.Forms.CheckBox();
            this.lblPropReadOnly = new System.Windows.Forms.Label();
            this.chkPropReadOnly = new System.Windows.Forms.CheckBox();
            this.tlpSectionInfo = new System.Windows.Forms.TableLayoutPanel();
            this.txtBaseName = new System.Windows.Forms.TextBox();
            this.lblBaseName = new System.Windows.Forms.Label();
            this.txtSectionName = new System.Windows.Forms.TextBox();
            this.lblSection = new System.Windows.Forms.Label();
            this.txtNamespace = new System.Windows.Forms.TextBox();
            this.lblNamespace = new System.Windows.Forms.Label();
            this.tpgScript = new System.Windows.Forms.TabPage();
            this.txtScript = new System.Windows.Forms.TextBox();
            this.tabConfigView.SuspendLayout();
            this.tpgEditor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splSection)).BeginInit();
            this.splSection.Panel1.SuspendLayout();
            this.splSection.Panel2.SuspendLayout();
            this.splSection.SuspendLayout();
            this.tlpConfigBody.SuspendLayout();
            this.tlpKeyProperty.SuspendLayout();
            this.pnlValueProperty.SuspendLayout();
            this.tlpValueProperty.SuspendLayout();
            this.pnlPropContent.SuspendLayout();
            this.tlpSectionInfo.SuspendLayout();
            this.tpgScript.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabConfigView
            // 
            this.tabConfigView.Controls.Add(this.tpgEditor);
            this.tabConfigView.Controls.Add(this.tpgScript);
            this.tabConfigView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabConfigView.Location = new System.Drawing.Point(0, 0);
            this.tabConfigView.Name = "tabConfigView";
            this.tabConfigView.SelectedIndex = 0;
            this.tabConfigView.Size = new System.Drawing.Size(612, 503);
            this.tabConfigView.TabIndex = 4;
            this.tabConfigView.SelectedIndexChanged += new System.EventHandler(this.TabConfigView_SelectedIndexChanged);
            // 
            // tpgEditor
            // 
            this.tpgEditor.Controls.Add(this.splSection);
            this.tpgEditor.Controls.Add(this.tlpSectionInfo);
            this.tpgEditor.Location = new System.Drawing.Point(4, 22);
            this.tpgEditor.Name = "tpgEditor";
            this.tpgEditor.Padding = new System.Windows.Forms.Padding(3);
            this.tpgEditor.Size = new System.Drawing.Size(604, 477);
            this.tpgEditor.TabIndex = 0;
            this.tpgEditor.Text = "Editor";
            this.tpgEditor.UseVisualStyleBackColor = true;
            // 
            // splSection
            // 
            this.splSection.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splSection.Location = new System.Drawing.Point(3, 87);
            this.splSection.Name = "splSection";
            this.splSection.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splSection.Panel1
            // 
            this.splSection.Panel1.Controls.Add(this.tlpConfigBody);
            // 
            // splSection.Panel2
            // 
            this.splSection.Panel2.Controls.Add(this.tlpKeyProperty);
            this.splSection.Size = new System.Drawing.Size(598, 387);
            this.splSection.SplitterDistance = 143;
            this.splSection.TabIndex = 4;
            // 
            // tlpConfigBody
            // 
            this.tlpConfigBody.ColumnCount = 2;
            this.tlpConfigBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpConfigBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfigBody.Controls.Add(this.lblComment, 0, 0);
            this.tlpConfigBody.Controls.Add(this.txtSectionComment, 1, 0);
            this.tlpConfigBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpConfigBody.Location = new System.Drawing.Point(0, 0);
            this.tlpConfigBody.Name = "tlpConfigBody";
            this.tlpConfigBody.RowCount = 1;
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 143F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 143F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 143F));
            this.tlpConfigBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 143F));
            this.tlpConfigBody.Size = new System.Drawing.Size(598, 143);
            this.tlpConfigBody.TabIndex = 2;
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblComment.Location = new System.Drawing.Point(3, 0);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(72, 143);
            this.lblComment.TabIndex = 6;
            this.lblComment.Text = "Comment";
            this.lblComment.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSectionComment
            // 
            this.txtSectionComment.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSectionComment.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSectionComment.Location = new System.Drawing.Point(81, 3);
            this.txtSectionComment.Multiline = true;
            this.txtSectionComment.Name = "txtSectionComment";
            this.txtSectionComment.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtSectionComment.Size = new System.Drawing.Size(514, 137);
            this.txtSectionComment.TabIndex = 3;
            this.txtSectionComment.WordWrap = false;
            this.txtSectionComment.TextChanged += new System.EventHandler(this.TxtSectionComment_TextChanged);
            // 
            // tlpKeyProperty
            // 
            this.tlpKeyProperty.ColumnCount = 2;
            this.tlpKeyProperty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpKeyProperty.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68F));
            this.tlpKeyProperty.Controls.Add(this.lstKeyList, 0, 0);
            this.tlpKeyProperty.Controls.Add(this.pnlValueProperty, 1, 0);
            this.tlpKeyProperty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKeyProperty.Location = new System.Drawing.Point(0, 0);
            this.tlpKeyProperty.Margin = new System.Windows.Forms.Padding(0);
            this.tlpKeyProperty.Name = "tlpKeyProperty";
            this.tlpKeyProperty.RowCount = 1;
            this.tlpKeyProperty.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKeyProperty.Size = new System.Drawing.Size(598, 240);
            this.tlpKeyProperty.TabIndex = 9;
            // 
            // lstKeyList
            // 
            this.lstKeyList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstKeyList.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstKeyList.FormattingEnabled = true;
            this.lstKeyList.ItemHeight = 14;
            this.lstKeyList.Location = new System.Drawing.Point(3, 3);
            this.lstKeyList.Name = "lstKeyList";
            this.lstKeyList.Size = new System.Drawing.Size(185, 234);
            this.lstKeyList.TabIndex = 1;
            this.lstKeyList.SelectedIndexChanged += new System.EventHandler(this.LstKeyList_SelectedIndexChanged);
            // 
            // pnlValueProperty
            // 
            this.pnlValueProperty.AutoScroll = true;
            this.pnlValueProperty.Controls.Add(this.tlpValueProperty);
            this.pnlValueProperty.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlValueProperty.Location = new System.Drawing.Point(194, 3);
            this.pnlValueProperty.Name = "pnlValueProperty";
            this.pnlValueProperty.Size = new System.Drawing.Size(401, 234);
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
            this.tlpValueProperty.Controls.Add(this.cmbPropType, 1, 2);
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
            this.tlpValueProperty.Size = new System.Drawing.Size(384, 306);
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
            this.txtPropKeyName.Size = new System.Drawing.Size(314, 22);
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
            this.txtPropName.Size = new System.Drawing.Size(314, 22);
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
            // cmbPropType
            // 
            this.cmbPropType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPropType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPropType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPropType.FormattingEnabled = true;
            this.cmbPropType.Location = new System.Drawing.Point(67, 59);
            this.cmbPropType.Name = "cmbPropType";
            this.cmbPropType.Size = new System.Drawing.Size(314, 20);
            this.cmbPropType.TabIndex = 5;
            this.cmbPropType.SelectedIndexChanged += new System.EventHandler(this.CmbPropType_SelectedIndexChanged);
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
            this.txtPropOptions.Size = new System.Drawing.Size(314, 22);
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
            this.txtPropMin.Size = new System.Drawing.Size(314, 22);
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
            this.txtPropMax.Size = new System.Drawing.Size(314, 22);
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
            this.pnlPropContent.Controls.Add(this.cmbPropContent);
            this.pnlPropContent.Controls.Add(this.txtPropContent);
            this.pnlPropContent.Location = new System.Drawing.Point(67, 169);
            this.pnlPropContent.Name = "pnlPropContent";
            this.pnlPropContent.Size = new System.Drawing.Size(314, 22);
            this.pnlPropContent.TabIndex = 13;
            // 
            // chkPropContent
            // 
            this.chkPropContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkPropContent.Location = new System.Drawing.Point(0, 0);
            this.chkPropContent.Name = "chkPropContent";
            this.chkPropContent.Size = new System.Drawing.Size(314, 22);
            this.chkPropContent.TabIndex = 2;
            this.chkPropContent.UseVisualStyleBackColor = true;
            this.chkPropContent.Visible = false;
            this.chkPropContent.CheckedChanged += new System.EventHandler(this.PropertyCheck_CheckedChanged);
            // 
            // cmbPropContent
            // 
            this.cmbPropContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPropContent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPropContent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbPropContent.FormattingEnabled = true;
            this.cmbPropContent.Location = new System.Drawing.Point(0, 0);
            this.cmbPropContent.Name = "cmbPropContent";
            this.cmbPropContent.Size = new System.Drawing.Size(314, 20);
            this.cmbPropContent.TabIndex = 1;
            this.cmbPropContent.Visible = false;
            this.cmbPropContent.SelectedIndexChanged += new System.EventHandler(this.CmbPropContent_SelectedIndexChanged);
            this.cmbPropContent.Leave += new System.EventHandler(this.PropertyEditor_Leave);
            // 
            // txtPropContent
            // 
            this.txtPropContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPropContent.Location = new System.Drawing.Point(0, 0);
            this.txtPropContent.Name = "txtPropContent";
            this.txtPropContent.Size = new System.Drawing.Size(314, 22);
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
            this.txtPropDescription.Size = new System.Drawing.Size(314, 66);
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
            // tlpSectionInfo
            // 
            this.tlpSectionInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpSectionInfo.ColumnCount = 2;
            this.tlpSectionInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpSectionInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSectionInfo.Controls.Add(this.txtBaseName, 1, 2);
            this.tlpSectionInfo.Controls.Add(this.lblBaseName, 0, 2);
            this.tlpSectionInfo.Controls.Add(this.txtSectionName, 1, 1);
            this.tlpSectionInfo.Controls.Add(this.lblSection, 0, 1);
            this.tlpSectionInfo.Controls.Add(this.txtNamespace, 1, 0);
            this.tlpSectionInfo.Controls.Add(this.lblNamespace, 0, 0);
            this.tlpSectionInfo.Location = new System.Drawing.Point(3, 3);
            this.tlpSectionInfo.Name = "tlpSectionInfo";
            this.tlpSectionInfo.RowCount = 3;
            this.tlpSectionInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpSectionInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpSectionInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tlpSectionInfo.Size = new System.Drawing.Size(598, 83);
            this.tlpSectionInfo.TabIndex = 3;
            // 
            // txtBaseName
            // 
            this.txtBaseName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBaseName.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBaseName.Location = new System.Drawing.Point(81, 59);
            this.txtBaseName.Name = "txtBaseName";
            this.txtBaseName.Size = new System.Drawing.Size(514, 22);
            this.txtBaseName.TabIndex = 8;
            // 
            // lblBaseName
            // 
            this.lblBaseName.AutoSize = true;
            this.lblBaseName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBaseName.Location = new System.Drawing.Point(3, 56);
            this.lblBaseName.Name = "lblBaseName";
            this.lblBaseName.Size = new System.Drawing.Size(72, 28);
            this.lblBaseName.TabIndex = 7;
            this.lblBaseName.Text = "BaseName";
            this.lblBaseName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSectionName
            // 
            this.txtSectionName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSectionName.Location = new System.Drawing.Point(81, 31);
            this.txtSectionName.Name = "txtSectionName";
            this.txtSectionName.ReadOnly = true;
            this.txtSectionName.Size = new System.Drawing.Size(514, 22);
            this.txtSectionName.TabIndex = 6;
            // 
            // lblSection
            // 
            this.lblSection.AutoSize = true;
            this.lblSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSection.Location = new System.Drawing.Point(3, 28);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(72, 28);
            this.lblSection.TabIndex = 5;
            this.lblSection.Text = "Section";
            this.lblSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNamespace
            // 
            this.txtNamespace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNamespace.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNamespace.Location = new System.Drawing.Point(81, 3);
            this.txtNamespace.Name = "txtNamespace";
            this.txtNamespace.Size = new System.Drawing.Size(514, 22);
            this.txtNamespace.TabIndex = 4;
            // 
            // lblNamespace
            // 
            this.lblNamespace.AutoSize = true;
            this.lblNamespace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNamespace.Location = new System.Drawing.Point(3, 0);
            this.lblNamespace.Name = "lblNamespace";
            this.lblNamespace.Size = new System.Drawing.Size(72, 28);
            this.lblNamespace.TabIndex = 3;
            this.lblNamespace.Text = "Namespace";
            this.lblNamespace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tpgScript
            // 
            this.tpgScript.Controls.Add(this.txtScript);
            this.tpgScript.Location = new System.Drawing.Point(4, 22);
            this.tpgScript.Name = "tpgScript";
            this.tpgScript.Padding = new System.Windows.Forms.Padding(3);
            this.tpgScript.Size = new System.Drawing.Size(604, 477);
            this.tpgScript.TabIndex = 1;
            this.tpgScript.Text = "Script";
            this.tpgScript.UseVisualStyleBackColor = true;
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
            this.txtScript.Size = new System.Drawing.Size(598, 471);
            this.txtScript.TabIndex = 2;
            this.txtScript.WordWrap = false;
            // 
            // SectionSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabConfigView);
            this.Name = "SectionSetting";
            this.Size = new System.Drawing.Size(612, 503);
            this.tabConfigView.ResumeLayout(false);
            this.tpgEditor.ResumeLayout(false);
            this.splSection.Panel1.ResumeLayout(false);
            this.splSection.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splSection)).EndInit();
            this.splSection.ResumeLayout(false);
            this.tlpConfigBody.ResumeLayout(false);
            this.tlpConfigBody.PerformLayout();
            this.tlpKeyProperty.ResumeLayout(false);
            this.pnlValueProperty.ResumeLayout(false);
            this.pnlValueProperty.PerformLayout();
            this.tlpValueProperty.ResumeLayout(false);
            this.tlpValueProperty.PerformLayout();
            this.pnlPropContent.ResumeLayout(false);
            this.pnlPropContent.PerformLayout();
            this.tlpSectionInfo.ResumeLayout(false);
            this.tlpSectionInfo.PerformLayout();
            this.tpgScript.ResumeLayout(false);
            this.tpgScript.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolTip tipKeyInfo;
        private System.Windows.Forms.TabControl tabConfigView;
        private System.Windows.Forms.TabPage tpgEditor;
        private System.Windows.Forms.TableLayoutPanel tlpConfigBody;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.TextBox txtSectionComment;
        private System.Windows.Forms.TabPage tpgScript;
        private System.Windows.Forms.TextBox txtScript;
        private System.Windows.Forms.SplitContainer splSection;
        private System.Windows.Forms.TableLayoutPanel tlpKeyProperty;
        private System.Windows.Forms.ListBox lstKeyList;
        private System.Windows.Forms.Panel pnlValueProperty;
        private System.Windows.Forms.TableLayoutPanel tlpValueProperty;
        private System.Windows.Forms.Label lblPropKeyName;
        private System.Windows.Forms.TextBox txtPropKeyName;
        private System.Windows.Forms.Label lblPropName;
        private System.Windows.Forms.TextBox txtPropName;
        private System.Windows.Forms.Label lblPropType;
        private System.Windows.Forms.ComboBox cmbPropType;
        private System.Windows.Forms.Label lblPropOptions;
        private System.Windows.Forms.TextBox txtPropOptions;
        private System.Windows.Forms.Label lblPropMin;
        private System.Windows.Forms.TextBox txtPropMin;
        private System.Windows.Forms.Label lblPropMax;
        private System.Windows.Forms.TextBox txtPropMax;
        private System.Windows.Forms.Label lblPropContent;
        private System.Windows.Forms.Panel pnlPropContent;
        private System.Windows.Forms.CheckBox chkPropContent;
        private System.Windows.Forms.ComboBox cmbPropContent;
        private System.Windows.Forms.TextBox txtPropContent;
        private System.Windows.Forms.Label lblPropDescription;
        private System.Windows.Forms.TextBox txtPropDescription;
        private System.Windows.Forms.Label lblPropVisible;
        private System.Windows.Forms.CheckBox chkPropVisible;
        private System.Windows.Forms.Label lblPropReadOnly;
        private System.Windows.Forms.CheckBox chkPropReadOnly;
        private System.Windows.Forms.TableLayoutPanel tlpSectionInfo;
        private System.Windows.Forms.TextBox txtBaseName;
        private System.Windows.Forms.Label lblBaseName;
        private System.Windows.Forms.TextBox txtSectionName;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.TextBox txtNamespace;
        private System.Windows.Forms.Label lblNamespace;
    }
}
