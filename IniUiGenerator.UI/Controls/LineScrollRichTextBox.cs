using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace IniUiGenerator.UI.Controls
{
    /// <summary>
    /// 滾輪直接按行捲動的 <see cref="RichTextBox"/>，略過原生的平滑捲動動畫。
    /// </summary>
    public class LineScrollRichTextBox : RichTextBox
    {
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int EM_LINESCROLL = 0x00B6;

        // 觸控板等裝置一次送不滿一格，累積到滿一行才捲
        private int _wheelRemainder;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        /// <inheritdoc />
        protected override void WndProc(ref Message m)
        {
            // Ctrl + 滾輪是縮放，交回原生處理
            if (m.Msg != WM_MOUSEWHEEL || (ModifierKeys & Keys.Control) != 0)
            {
                base.WndProc(ref m);
                return;
            }

            var delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);
            _wheelRemainder += delta * LinesPerNotch();
            var lines = _wheelRemainder / SystemInformation.MouseWheelScrollDelta;
            _wheelRemainder %= SystemInformation.MouseWheelScrollDelta;

            if (lines != 0) SendMessage(Handle, EM_LINESCROLL, IntPtr.Zero, (IntPtr)(-lines));
            m.Result = IntPtr.Zero;
        }

        private int LinesPerNotch()
        {
            var lines = SystemInformation.MouseWheelScrollLines;
            // -1 代表系統設定為一次捲一頁
            return lines >= 0 ? lines : Math.Max(1, ClientSize.Height / Font.Height - 1);
        }
    }
}