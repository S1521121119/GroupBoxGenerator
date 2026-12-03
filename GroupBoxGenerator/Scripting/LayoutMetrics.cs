using GroupBoxGenerator.Models;
using GroupBoxGenerator.Output;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GroupBoxGenerator.Scripting
{
    /// <summary>
    /// GroupBox 的排版常數與尺寸公式。
    /// <para>
    /// <b>只有 <see cref="ScriptBuilder"/> 可以使用本類別。</b>
    /// 算出來的數字會寫進 Script，之後 <see cref="CustomGroupBoxRenderer"/> 與 <see cref="CodeGenerator"/>
    /// 都只讀 Script 裡的座標，不得回頭呼叫這裡重算。
    /// </para>
    /// </summary>
    public static class LayoutMetrics
    {
        /// <summary>GroupBox 外框線到內容的距離，套用於左、右、下三邊。</summary>
        public const int Pad = 10;

        /// <summary>Label 與輸入控制項之間的間隙。</summary>
        public const int LabelGap = 10;

        /// <summary>輸入控制項的寬度。</summary>
        public const int CtrlWidth = 160;

        /// <summary>Label 的固定高度。控制項會對齊到 Label 的中線。</summary>
        public const int LabelHeight = 26;

        /// <summary>
        /// 列與列之間的距離，等於 WinForms 預設 <c>Margin(3,3,3,3)</c> 的上緣加下緣。
        /// <para>
        /// 列距不是固定值：下一列的頂端 = 上一列頂端 + <b>上一列控制項的自然高度</b> + 本常數。
        /// 因為 TextBox 與 ComboBox 的高度不同，實際列距會在 26～28 之間浮動。
        /// </para>
        /// </summary>
        public const int RowMargin = 6;

        /// <summary>
        /// 第一列控制項距離內容區頂端的距離，取 <c>Margin.Top</c>。
        /// <para>
        /// 上緣刻意用 3 而非 <see cref="Pad"/>：內容區頂端已經在標題帶之下
        /// （見 <see cref="MeasureContentTop"/>），再留 10px 會讓標題與第一列之間過鬆。
        /// </para>
        /// </summary>
        public const int TopMargin = 3;

        /// <summary>
        /// Label 量測寬度之外再加的餘裕。
        /// <para>
        /// <see cref="TextRenderer.MeasureText(string, Font)"/> 回傳的寬度比 Label 實際排版所需略窄，
        /// 差幾個像素就會讓「Host Call Log Level」這種長標籤折成兩行。多留一點寬度把它擋掉。
        /// </para>
        /// </summary>
        public const int LabelSlack = 8;

        /// <summary>
        /// 取所有 Label 文字寬度的最大值。
        /// </summary>
        /// <param name="labels">要量測的顯示文字。</param>
        /// <param name="font">量測用字型，通常取自 Preview 容器。</param>
        /// <returns>最大寬度（像素）；清單為空時回傳 0。</returns>
        public static int MeasureLabelWidth(IEnumerable<string> labels, Font font)
        {
            var max = 0;
            foreach (var label in labels)
            {
                var width = TextRenderer.MeasureText(label ?? string.Empty, font).Width;
                if (width > max) max = width;
            }
            return max == 0 ? 0 : max + LabelSlack;
        }

        /// <summary>
        /// 量出 GroupBox 內容區的頂端 Y 座標，也就是標題帶佔掉的高度。
        /// <para>
        /// 這個值跟著字型走（預設字型下為 15），不能寫死。<c>Padding</c> 先歸零，
        /// 因為產出的 GroupBox 一律是 <c>Padding(0,0,0,0)</c>。
        /// </para>
        /// </summary>
        /// <param name="font">GroupBox 使用的字型。</param>
        /// <returns>內容區頂端相對 GroupBox 左上角的 Y 座標。</returns>
        public static int MeasureContentTop(Font font)
        {
            using (var groupBox = new GroupBox { Font = font, Padding = Padding.Empty })
            {
                return groupBox.DisplayRectangle.Top;
            }
        }

        /// <summary>
        /// 取某個型別對應控制項在指定字型下的自然高度。
        /// <para>
        /// 必須用量的而不能寫死：TextBox / ComboBox / NumericUpDown 會依字型自行決定高度，
        /// 外部指定的 <c>Height</c> 會被直接忽略。硬寫一個數字進去只會讓腳本與畫面對不上。
        /// </para>
        /// </summary>
        /// <param name="kind">值的型別種類。</param>
        /// <param name="font">控制項使用的字型。</param>
        /// <returns>該控制項的自然高度（像素）。</returns>
        public static int NaturalHeight(ValueKind kind, Font font)
        {
            switch (kind)
            {
                case ValueKind.Enum:
                    using (var control = new ComboBox { Font = font }) return control.Height;

                case ValueKind.Bool:
                    using (var control = new CheckBox { Font = font }) return control.Height;

                case ValueKind.Int:
                case ValueKind.Double:
                    using (var control = new NumericUpDown { Font = font }) return control.Height;

                default:
                    using (var control = new TextBox { Font = font }) return control.Height;
            }
        }

        /// <summary>
        /// 取輸入控制項那一欄的 X 座標。
        /// </summary>
        public static int CtrlLeft(int labelWidth)
        {
            return Pad + labelWidth + LabelGap;
        }

        /// <summary>
        /// 取 Label 的 Y 座標，讓 Label 與同一列的控制項共用中線。
        /// </summary>
        /// <param name="ctrlTop">同一列控制項的頂端 Y。</param>
        /// <param name="ctrlHeight">同一列控制項的高度。</param>
        public static int LabelTop(int ctrlTop, int ctrlHeight)
        {
            return ctrlTop + ctrlHeight / 2 - LabelHeight / 2;
        }

        /// <summary>
        /// 依最寬的 Label 與最後一列的底端算出 GroupBox 尺寸。
        /// </summary>
        /// <param name="labelWidth">Label 欄的寬度。</param>
        /// <param name="lastCtrlBottom">最後一列控制項的底端 Y。</param>
        public static Size MeasureGroupBox(int labelWidth, int lastCtrlBottom)
        {
            return new Size(CtrlLeft(labelWidth) + CtrlWidth + Pad, lastCtrlBottom + Pad);
        }
    }
}