using System;
using System.Drawing;
using System.Windows.Forms;

namespace GroupBoxGenerator
{
    /// <summary>
    /// 依 <see cref="GenerationScript"/> 建出可互動的 GroupBox 控制項樹，供 Preview 分頁使用。
    /// <para>
    /// 本類別<b>只讀腳本</b>：不得引用 SectionModel，也不得呼叫 NamingHelper 或 LayoutMetrics。
    /// 所有名稱與座標都直接取自腳本裡的字面值。Preview 畫得出來，就代表腳本的資訊足夠自足。
    /// </para>
    /// </summary>
    public static class GroupBoxRenderer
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

            foreach (var field in script.Fields)
            {
                groupBox.Controls.Add(BuildLabel(field, toolTip));
                groupBox.Controls.Add(BuildControl(field));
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

            if (toolTip != null)
            {
                toolTip.SetToolTip(label, BuildToolTipText(field));
            }

            return label;
        }

        /// <summary>
        /// 組 tooltip 文字。註解為空時只留 Key Name 那一行。
        /// </summary>
        private static string BuildToolTipText(ScriptField field)
        {
            var text = "Key Name: " + (field.KeyName ?? string.Empty);
            if (!string.IsNullOrEmpty(field.Comment))
            {
                text += Environment.NewLine + "Comment: " + field.Comment;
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
            else if (ScriptKind.Is(field.Kind, ScriptKind.Int))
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
            comboBox.SelectedIndex = index >= 0 ? index : (comboBox.Items.Count > 0 ? 0 : -1);
            return comboBox;
        }

        /// <summary>
        /// 建出不帶文字的 CheckBox。Label 由左側那一欄負責，排版才能與其他列對齊。
        /// </summary>
        private static CheckBox BuildCheckBox(ScriptField field)
        {
            bool value;
            ScriptValidator.TryParseBool(field.Content, out value);

            // AutoSize 必須關掉，否則 CheckBox 會忽略腳本給的高度而自行縮放。
            return new CheckBox { Text = string.Empty, Checked = value, AutoSize = false };
        }

        /// <summary>
        /// 建出套好範圍的 NumericUpDown。腳本未指定範圍時退回 int 全範圍。
        /// </summary>
        private static NumericUpDown BuildNumericUpDown(ScriptField field)
        {
            var min = field.Min ?? int.MinValue;
            var max = field.Max ?? int.MaxValue;

            int content;
            if (!int.TryParse(field.Content, out content)) content = 0;
            if (content < min) content = min;
            if (content > max) content = max;

            return new NumericUpDown
            {
                Minimum = min,
                Maximum = max,
                Value = content
            };
        }
    }
}
