using IniUiGenerator.Core.Models;
using IniUiGenerator.Core.Scripting;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace IniUiGenerator.Core.Output
{
    /// <summary>
    /// 依 <see cref="GenerationScript"/> 建出可互動的 GroupBox 控制項樹，供 Preview 分頁使用。
    /// <para>
    /// 本類別<b>只讀腳本</b>：不得引用 ConfigSection，也不得呼叫 NamingHelper 或 LayoutMetrics。
    /// 所有名稱與座標都直接取自腳本裡的字面值。Preview 畫得出來，就代表腳本的資訊足夠自足。
    /// </para>
    /// </summary>
    public static class CustomGroupBoxRenderer
    {
        /// <summary>
        /// 建出 GroupBox。控制項可打字、可下拉，但改動不會回寫腳本或 Config 分頁。
        /// </summary>
        /// <param name="script">來源腳本。</param>
        /// <param name="toolTip">共用的 ToolTip 元件，掛在每個 Label 上。</param>
        /// <returns>已填好子控制項的 GroupBox。</returns>
        public static GroupBox Build(GenerationScript script, ToolTip toolTip)
        {
            var layout = script.Layout;

            // Padding 歸零 + 貼齊原點：產出的 UserControl 就是這樣擺，Preview 要跟它一致。
            var groupBox = new GroupBox
            {
                Name = layout.GroupBoxName,
                Text = layout.GroupBoxText,
                Padding = Padding.Empty,
                Location = Point.Empty,
                Size = new Size(layout.GroupBoxWidth, layout.GroupBoxHeight)
            };

            if (layout.Font != null)
            {
                groupBox.Font = new Font(layout.Font.Name, layout.Font.Size, FontStyle.Regular, GraphicsUnit.Point);
            }

            // 隱藏列照樣建、照樣加進去，只是 Visible = false：Copy 以這棵樹當範本，
            // 產出的 Designer 也保留這兩個控制項，三邊要一致。
            foreach (var field in script.Fields)
            {
                var label = BuildLabel(field, toolTip);
                var control = BuildControl(field);
                label.Visible = field.Visible;
                control.Visible = field.Visible;
                control.Enabled = !field.ReadOnly;

                groupBox.Controls.Add(label);
                groupBox.Controls.Add(control);
            }

            return groupBox;
        }

        /// <summary>
        /// 建出右對齊的 Label，並掛上兩行格式的 tooltip。
        /// </summary>
        private static Label BuildLabel(ScriptField field, ToolTip toolTip)
        {
            var label = new Label
            {
                Name = field.LabelName,
                Text = field.LabelText,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(field.LabelBounds.X, field.LabelBounds.Y),
                Size = new Size(field.LabelBounds.Width, field.LabelBounds.Height)
            };

            toolTip?.SetToolTip(label, BuildToolTipText(field));

            return label;
        }

        /// <summary>
        /// 組 tooltip 文字。註解為空時只留 Key Name 那一行。
        /// </summary>
        private static string BuildToolTipText(ScriptField field)
        {
            var text = "Key Name: " + (field.KeyName ?? string.Empty);
            if (!string.IsNullOrEmpty(field.Description))
            {
                text += Environment.NewLine + "Description: " + field.Description;
            }
            return text;
        }

        /// <summary>
        /// 依 <see cref="ScriptField.Kind"/> 建出對應的輸入控制項。
        /// </summary>
        private static Control BuildControl(ScriptField field)
        {
            Control control;

            if (ScriptKind.Is(field.Kind, ScriptKind.Enum))
            {
                control = BuildComboBox(field);
            }
            else if (ScriptKind.Is(field.Kind, ScriptKind.Bool))
            {
                control = BuildCheckBox(field);
            }
            else if (ScriptKind.Is(field.Kind, ScriptKind.Int) || ScriptKind.Is(field.Kind, ScriptKind.Double))
            {
                control = BuildNumericUpDown(field);
            }
            else
            {
                control = new TextBox { Text = field.Content ?? string.Empty };
            }

            control.Name = field.ControlName;
            control.Location = new Point(field.ControlBounds.X, field.ControlBounds.Y);
            control.Size = new Size(field.ControlBounds.Width, field.ControlBounds.Height);

            // Anchor 要在 Location/Size 之後設，版面引擎才會以腳本給的邊界算錨點距離。
            // 與產出的 Designer 程式碼一致：輸入控制項跟著 GroupBox 變寬，Label 不動。
            control.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            return control;
        }

        /// <summary>
        /// 建出唯讀下拉的 ComboBox。項目取自 Options 的 ini 原字，不是 enum 成員名。
        /// </summary>
        private static ComboBox BuildComboBox(ScriptField field)
        {
            var comboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            if (field.Options != null)
            {
                foreach (var option in field.Options)
                {
                    if (option != null) comboBox.Items.Add(option.Value);
                }
            }

            var index = comboBox.Items.IndexOf(field.Content ?? string.Empty);
            comboBox.SelectedIndex = index >= 0 ? index : comboBox.Items.Count > 0 ? 0 : -1;
            return comboBox;
        }

        /// <summary>
        /// 建出不帶文字的 CheckBox。Label 由左側那一欄負責，排版才能與其他列對齊。
        /// </summary>
        private static CheckBox BuildCheckBox(ScriptField field)
        {
            ScriptValidator.TryParseBool(field.Content, out bool value);

            // AutoSize 必須關掉，否則 CheckBox 會忽略腳本給的高度而自行縮放。
            return new CheckBox { Text = string.Empty, Checked = value, AutoSize = false };
        }

        /// <summary>
        /// 建出套好範圍的 NumericUpDown，Int 與 Double 共用。
        /// <para>
        /// Double 多設 <c>DecimalPlaces</c> 與對應的 <c>Increment</c>；
        /// 預設的 0 位會把 3.14 顯示成 3，等於退化成整數框。
        /// </para>
        /// </summary>
        private static NumericUpDown BuildNumericUpDown(ScriptField field)
        {
            var places = Places(field);
            var min = Bound(field.Min, field, false);
            var max = Bound(field.Max, field, true);
            if (min > max) max = min;

            if (!decimal.TryParse(field.Content, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal content))
                content = 0;
            if (content < min) content = min;
            if (content > max) content = max;

            var increment = 1m;
            for (var i = 0; i < places; i++) increment /= 10m;

            return new NumericUpDown
            {
                DecimalPlaces = places,
                Increment = increment,
                Minimum = min,
                Maximum = max,
                Value = content
            };
        }

        /// <summary>
        /// 取小數位數，夾在 NumericUpDown 接受的範圍內。
        /// </summary>
        private static int Places(ScriptField field)
        {
            if (field.DecimalPlaces < 0) return 0;
            return field.DecimalPlaces > 15 ? 15 : field.DecimalPlaces;
        }

        /// <summary>
        /// 把腳本的邊界換成 decimal。<c>null</c> 代表無界，依型別退回安全的極值。
        /// </summary>
        private static decimal Bound(double? value, ScriptField field, bool upper)
        {
            var fallback = ScriptKind.Is(field.Kind, ScriptKind.Int)
                ? upper ? int.MaxValue : int.MinValue
                : upper ? ScriptDefaults.UnboundedNumeric : -ScriptDefaults.UnboundedNumeric;

            if (!value.HasValue || double.IsNaN(value.Value) || double.IsInfinity(value.Value)) return fallback;
            if (value.Value <= (double)-ScriptDefaults.UnboundedNumeric) return -ScriptDefaults.UnboundedNumeric;
            if (value.Value >= (double)ScriptDefaults.UnboundedNumeric) return ScriptDefaults.UnboundedNumeric;
            return (decimal)value.Value;
        }
    }
}