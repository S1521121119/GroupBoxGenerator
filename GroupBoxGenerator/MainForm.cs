using System;
using System.Drawing;
using System.IO;
using System.Reflection;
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

        private void BtnAnalysis_Click(object sender, EventArgs e)
        {

        }

        private void BtnRendering_Click(object sender, EventArgs e)
        {

        }

        private void BtnGenerator_Click(object sender, EventArgs e)
        {

        }
    }
}