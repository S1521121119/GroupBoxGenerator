namespace GroupBoxGenerator.Controls
{
    partial class SectionPreview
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
            this.ttKeyInfo = new System.Windows.Forms.ToolTip(this.components);
            this.ttCopied = new System.Windows.Forms.ToolTip(this.components);
            this.tlpPreview = new System.Windows.Forms.TableLayoutPanel();
            this.pnlGroupBox = new System.Windows.Forms.Panel();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnCopy = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.tlpPreview.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpPreview
            // 
            this.tlpPreview.ColumnCount = 4;
            this.tlpPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpPreview.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpPreview.Controls.Add(this.pnlGroupBox, 0, 0);
            this.tlpPreview.Controls.Add(this.btnEdit, 1, 0);
            this.tlpPreview.Controls.Add(this.btnCopy, 2, 0);
            this.tlpPreview.Controls.Add(this.btnExport, 3, 0);
            this.tlpPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPreview.Location = new System.Drawing.Point(0, 0);
            this.tlpPreview.Name = "tlpPreview";
            this.tlpPreview.RowCount = 1;
            this.tlpPreview.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPreview.Size = new System.Drawing.Size(655, 150);
            this.tlpPreview.TabIndex = 0;
            // 
            // pnlGroupBox
            // 
            this.pnlGroupBox.AutoScroll = true;
            this.pnlGroupBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGroupBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGroupBox.Location = new System.Drawing.Point(3, 3);
            this.pnlGroupBox.Name = "pnlGroupBox";
            this.pnlGroupBox.Size = new System.Drawing.Size(487, 144);
            this.pnlGroupBox.TabIndex = 1;
            this.pnlGroupBox.SizeChanged += new System.EventHandler(this.PnlGroupBox_SizeChanged);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(496, 3);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(48, 48);
            this.btnEdit.TabIndex = 0;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.BtnEdit_Click);
            // 
            // btnCopy
            // 
            this.btnCopy.Location = new System.Drawing.Point(550, 3);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(48, 48);
            this.btnCopy.TabIndex = 1;
            this.btnCopy.Text = "Copy";
            this.btnCopy.UseVisualStyleBackColor = true;
            this.btnCopy.Click += new System.EventHandler(this.BtnCopy_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(604, 3);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(48, 48);
            this.btnExport.TabIndex = 2;
            this.btnExport.Text = "Export";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.BtnExport_Click);
            // 
            // SectionPreview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlpPreview);
            this.Name = "SectionPreview";
            this.Size = new System.Drawing.Size(655, 150);
            this.tlpPreview.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolTip ttKeyInfo;
        private System.Windows.Forms.ToolTip ttCopied;
        private System.Windows.Forms.TableLayoutPanel tlpPreview;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnCopy;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Panel pnlGroupBox;
    }
}
