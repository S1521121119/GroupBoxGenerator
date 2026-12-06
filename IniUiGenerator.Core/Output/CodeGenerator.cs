using IniUiGenerator.Core.Models;
using IniUiGenerator.Core.Scripting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace IniUiGenerator.Core.Output
{
    /// <summary>
    /// 依 <see cref="GenerationScript"/> 產出四個 .cs 檔的內容。
    /// <para>
    /// 本類別<b>只讀腳本</b>：不得引用 ConfigSection，也不得呼叫 NamingHelper 或 LayoutMetrics。
    /// 所有類別名、欄位名、方法名與座標都直接輸出腳本裡的字面值，這裡不做任何推導或計算。
    /// </para>
    /// </summary>
    public static class CodeGenerator
    {
        /// <summary>取 UserControl 檔名。</summary>
        public static string ControlFileName(GenerationScript script)
        {
            return script.ControlClassName + ".cs";
        }

        /// <summary>取 Designer 檔名。</summary>
        public static string DesignerFileName(GenerationScript script)
        {
            return script.ControlClassName + ".Designer.cs";
        }

        /// <summary>取 Setting（enum 與 POCO）檔名。</summary>
        public static string SettingFileName(GenerationScript script)
        {
            return script.SettingClassName + ".cs";
        }

        /// <summary>取 Binder 檔名。</summary>
        public static string BinderFileName(GenerationScript script)
        {
            return script.BinderClassName + ".cs";
        }

        /// <summary>
        /// 產生 <c>{ControlClassName}.cs</c>：UserControl 本體，逐欄位的公開屬性與變更事件。控制項不認識 Binder。
        /// </summary>
        public static string GenerateControl(GenerationScript script)
        {
            var builder = new StringBuilder();

            builder.AppendLine("using System;");
            builder.AppendLine("using System.Windows.Forms;");
            builder.AppendLine();
            builder.AppendLine("namespace " + script.Namespace);
            builder.AppendLine("{");
            builder.AppendLine("    /// <summary>");
            builder.AppendLine("    /// " + EscapeXml(script.SectionName) + " 設定的輸入介面。");
            builder.AppendLine("    /// </summary>");
            builder.AppendLine("    public partial class " + script.ControlClassName + " : UserControl");
            builder.AppendLine("    {");

            for (var i = 0; i < script.Fields.Count; i++)
            {
                var field = script.Fields[i];
                if (i > 0) builder.AppendLine();
                AppendSummary(builder, "        ", field.KeyName + " 的值變更時觸發。");
                builder.AppendLine("        public event EventHandler<" + ClrTypeOf(field) + "> " + field.PropertyName + "ValueChanged;");
            }

            foreach (var field in script.Fields)
            {
                builder.AppendLine();
                AppendSummary(builder, "        ", DescriptionOf(field) + "\n可從任意執行緒存取。");
                builder.AppendLine("        public " + ClrTypeOf(field) + " " + field.PropertyName);
                builder.AppendLine("        {");
                builder.AppendLine("            get => Get" + field.PropertyName + "();");
                builder.AppendLine("            set => Set" + field.PropertyName + "(value);");
                builder.AppendLine("        }");
            }

            builder.AppendLine();
            AppendSummary(builder, "        ", "建立控制項。");
            builder.AppendLine("        public " + script.ControlClassName + "()");
            builder.AppendLine("        {");
            builder.AppendLine("            InitializeComponent();");
            builder.AppendLine("        }");

            foreach (var field in script.Fields)
            {
                AppendSetMethod(builder, field);
                AppendGetMethod(builder, field);
            }

            foreach (var field in script.Fields)
            {
                builder.AppendLine();
                AppendSummary(builder, "        ", "觸發 " + field.PropertyName + "ValueChanged。");
                builder.AppendLine("        protected virtual void On" + field.PropertyName + "ValueChanged(" + ClrTypeOf(field) + " e)");
                builder.AppendLine("        {");
                builder.AppendLine("            " + field.PropertyName + "ValueChanged?.Invoke(this, e);");
                builder.AppendLine("        }");
            }

            foreach (var field in script.Fields)
            {
                AppendHandlerMethod(builder, field);
            }

            builder.AppendLine("    }");
            builder.AppendLine("}");
            return builder.ToString();
        }

        /// <summary>
        /// 產出單一欄位的 private Set 方法，使用 <c>Action</c> 遞迴自呼叫的固定結構。
        /// 控制項接不住的值（超出範圍、未定義的列舉）在寫入前就拋例外。
        /// </summary>
        private static void AppendSetMethod(StringBuilder builder, ScriptField field)
        {
            var control = field.ControlName;

            builder.AppendLine();
            builder.AppendLine("        private " + NewModifier(field, "Set") + "void Set" + field.PropertyName + "(" + ClrTypeOf(field) + " value)");
            builder.AppendLine("        {");
            builder.AppendLine("            if (" + control + ".InvokeRequired)");
            builder.AppendLine("            {");
            builder.AppendLine("                " + control + ".Invoke(new Action(() => Set" + field.PropertyName + "(value)));");
            builder.AppendLine("            }");
            builder.AppendLine("            else");
            builder.AppendLine("            {");
            AppendSetGuard(builder, field);
            builder.AppendLine("                " + AssignToControl(field) + ";");
            builder.AppendLine("            }");
            builder.AppendLine("        }");
        }

        /// <summary>
        /// 產出寫入前的檢查。只有數值與列舉欄位需要。
        /// </summary>
        private static void AppendSetGuard(StringBuilder builder, ScriptField field)
        {
            var control = field.ControlName;
            string condition;
            string message;

            if (ScriptKind.Is(field.Kind, ScriptKind.Enum))
            {
                condition = "!System.Enum.IsDefined(typeof(" + field.EnumTypeName + "), value)";
                message = "\"" + field.PropertyName + " must be a defined " + field.EnumTypeName + " value.\"";
            }
            else if (IsNumeric(field))
            {
                condition = ScriptKind.Is(field.Kind, ScriptKind.Double)
                    ? "double.IsNaN(value) || value < (double)" + control + ".Minimum || value > (double)" + control + ".Maximum"
                    : "value < " + control + ".Minimum || value > " + control + ".Maximum";
                message = "$\"" + field.PropertyName + " must be between {" + control + ".Minimum} and {" + control + ".Maximum}.\"";
            }
            else
            {
                return;
            }

            builder.AppendLine("                if (" + condition + ")");
            builder.AppendLine("                {");
            builder.AppendLine("                    throw new ArgumentOutOfRangeException(nameof(value), value, " + message + ");");
            builder.AppendLine("                }");
            builder.AppendLine();
        }

        /// <summary>
        /// 產出單一欄位的 private Get 方法。一律用區域變數捱回，不用 <c>Func</c>。
        /// </summary>
        private static void AppendGetMethod(StringBuilder builder, ScriptField field)
        {
            var control = field.ControlName;
            var clrType = ClrTypeOf(field);

            builder.AppendLine();
            builder.AppendLine("        private " + NewModifier(field, "Get") + clrType + " Get" + field.PropertyName + "()");
            builder.AppendLine("        {");
            builder.AppendLine("            var result = default(" + clrType + ");");
            builder.AppendLine("            if (" + control + ".InvokeRequired)");
            builder.AppendLine("            {");
            builder.AppendLine("                " + control + ".Invoke(new Action(() => result = Get" + field.PropertyName + "()));");
            builder.AppendLine("            }");
            builder.AppendLine("            else");
            builder.AppendLine("            {");
            builder.AppendLine("                result = " + ReadFromControl(field) + ";");
            builder.AppendLine("            }");
            builder.AppendLine("            return result;");
            builder.AppendLine("        }");
        }

        /// <summary>
        /// 產出控制項事件的處理常式：把控制項目前的值轉發成 <c>{PropertyName}ValueChanged</c>。
        /// </summary>
        private static void AppendHandlerMethod(StringBuilder builder, ScriptField field)
        {
            var raise = "On" + field.PropertyName + "ValueChanged";

            builder.AppendLine();
            builder.AppendLine("        private void " + HandlerNameOf(field) + "(object sender, EventArgs e)");
            builder.AppendLine("        {");
            if (ScriptKind.Is(field.Kind, ScriptKind.Enum))
            {
                builder.AppendLine("            if (" + field.ControlName + ".SelectedItem is " + field.EnumTypeName + " value)");
                builder.AppendLine("            {");
                builder.AppendLine("                " + raise + "(value);");
                builder.AppendLine("            }");
            }
            else
            {
                builder.AppendLine("            " + raise + "(" + ReadFromControl(field) + ");");
            }
            builder.AppendLine("        }");
        }

        /// <summary>
        /// 取欄位控制項用來回報變更的事件名。
        /// </summary>
        private static string EventNameOf(ScriptField field)
        {
            if (ScriptKind.Is(field.Kind, ScriptKind.Enum)) return "SelectedIndexChanged";
            if (ScriptKind.Is(field.Kind, ScriptKind.Bool)) return "CheckedChanged";
            if (IsNumeric(field)) return "ValueChanged";
            return "TextChanged";
        }

        /// <summary>
        /// 事件處理常式名，例 <c>NudA_ValueChanged</c>。Control 與 Designer 共用。
        /// </summary>
        private static string HandlerNameOf(ScriptField field)
        {
            var name = field.ControlName;
            return char.ToUpperInvariant(name[0]) + name.Substring(1) + "_" + EventNameOf(field);
        }

        /// <summary>
        /// 欄位的說明文字；沒有 Description 時退回 KeyName。
        /// </summary>
        private static string DescriptionOf(ScriptField field)
        {
            return string.IsNullOrWhiteSpace(field.Description) ? field.KeyName : field.Description;
        }

        /// <summary>
        /// 產生 <c>{ControlClassName}.Designer.cs</c>：版面全部取自腳本的座標，這裡不算任何公式。
        /// </summary>
        public static string GenerateDesigner(GenerationScript script)
        {
            var layout = script.Layout;
            var builder = new StringBuilder();
            var numericFields = script.Fields.Where(IsNumeric).ToList();

            builder.AppendLine("namespace " + script.Namespace);
            builder.AppendLine("{");
            builder.AppendLine("    partial class " + script.ControlClassName);
            builder.AppendLine("    {");
            builder.AppendLine("        /// <summary>");
            builder.AppendLine("        /// Required designer variable.");
            builder.AppendLine("        /// </summary>");
            builder.AppendLine("        private System.ComponentModel.IContainer components = null;");
            builder.AppendLine();
            builder.AppendLine("        /// <summary>");
            builder.AppendLine("        /// Clean up any resources being used.");
            builder.AppendLine("        /// </summary>");
            builder.AppendLine("        /// <param name=\"disposing\">true if managed resources should be disposed; otherwise, false.</param>");
            builder.AppendLine("        protected override void Dispose(bool disposing)");
            builder.AppendLine("        {");
            builder.AppendLine("            if (disposing && (components != null))");
            builder.AppendLine("            {");
            builder.AppendLine("                components.Dispose();");
            builder.AppendLine("            }");
            builder.AppendLine("            base.Dispose(disposing);");
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        #region Component Designer generated code");
            builder.AppendLine();
            builder.AppendLine("        /// <summary>");
            builder.AppendLine("        /// Required method for Designer support - do not modify");
            builder.AppendLine("        /// the contents of this method with the code editor.");
            builder.AppendLine("        /// </summary>");
            builder.AppendLine("        private void InitializeComponent()");
            builder.AppendLine("        {");
            builder.AppendLine("            this." + layout.GroupBoxName + " = new System.Windows.Forms.GroupBox();");

            foreach (var field in script.Fields)
            {
                builder.AppendLine("            this." + field.LabelName + " = new System.Windows.Forms.Label();");
                builder.AppendLine("            this." + field.ControlName + " = new " + WinFormsTypeOf(field) + "();");
            }

            builder.AppendLine("            this." + layout.GroupBoxName + ".SuspendLayout();");
            foreach (var field in numericFields)
            {
                builder.AppendLine("            ((System.ComponentModel.ISupportInitialize)(this." + field.ControlName + ")).BeginInit();");
            }
            builder.AppendLine("            this.SuspendLayout();");
            builder.AppendLine("            // ");
            builder.AppendLine("            // " + layout.GroupBoxName);
            builder.AppendLine("            // ");

            foreach (var field in script.Fields)
            {
                builder.AppendLine("            this." + layout.GroupBoxName + ".Controls.Add(this." + field.LabelName + ");");
                builder.AppendLine("            this." + layout.GroupBoxName + ".Controls.Add(this." + field.ControlName + ");");
            }

            builder.AppendLine("            this." + layout.GroupBoxName + ".Dock = System.Windows.Forms.DockStyle.Fill;");
            builder.AppendLine("            this." + layout.GroupBoxName + ".Location = new System.Drawing.Point(0, 0);");
            builder.AppendLine("            this." + layout.GroupBoxName + ".Padding = new System.Windows.Forms.Padding(0);");
            builder.AppendLine("            this." + layout.GroupBoxName + ".Name = \"" + layout.GroupBoxName + "\";");
            builder.AppendLine("            this." + layout.GroupBoxName + ".Size = new System.Drawing.Size(" + layout.GroupBoxWidth + ", " + layout.GroupBoxHeight + ");");
            builder.AppendLine("            this." + layout.GroupBoxName + ".TabIndex = 0;");
            builder.AppendLine("            this." + layout.GroupBoxName + ".TabStop = false;");
            builder.AppendLine("            this." + layout.GroupBoxName + ".Text = " + Literal(layout.GroupBoxText) + ";");

            var tabIndex = 0;
            foreach (var field in script.Fields)
            {
                AppendLabelDesigner(builder, field, tabIndex++);
                AppendControlDesigner(builder, field, tabIndex++);
            }

            builder.AppendLine("            // ");
            builder.AppendLine("            // " + script.ControlClassName);
            builder.AppendLine("            // ");
            var font = layout.Font;
            if (font == null)
            {
                builder.AppendLine("            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);");
            }
            else
            {
                builder.AppendLine("            this.AutoScaleDimensions = new System.Drawing.SizeF("
                    + FloatLiteral(font.AutoScaleWidth) + ", " + FloatLiteral(font.AutoScaleHeight) + ");");
            }
            builder.AppendLine("            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;");
            if (font != null)
            {
                builder.AppendLine("            this.Font = new System.Drawing.Font(" + Literal(font.Name) + ", " + FloatLiteral(font.Size)
                    + ", System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));");
            }
            builder.AppendLine("            this.Controls.Add(this." + layout.GroupBoxName + ");");
            builder.AppendLine("            this.Name = \"" + script.ControlClassName + "\";");
            builder.AppendLine("            this.Size = new System.Drawing.Size(" + layout.GroupBoxWidth + ", " + layout.GroupBoxHeight + ");");
            builder.AppendLine("            this." + layout.GroupBoxName + ".ResumeLayout(false);");
            builder.AppendLine("            this." + layout.GroupBoxName + ".PerformLayout();");
            foreach (var field in numericFields)
            {
                builder.AppendLine("            ((System.ComponentModel.ISupportInitialize)(this." + field.ControlName + ")).EndInit();");
            }
            builder.AppendLine("            this.ResumeLayout(false);");
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        #endregion");
            builder.AppendLine();
            builder.AppendLine("        private System.Windows.Forms.GroupBox " + layout.GroupBoxName + ";");

            foreach (var field in script.Fields)
            {
                builder.AppendLine("        private System.Windows.Forms.Label " + field.LabelName + ";");
                builder.AppendLine("        private " + WinFormsTypeOf(field) + " " + field.ControlName + ";");
            }

            builder.AppendLine("    }");
            builder.AppendLine("}");
            return builder.ToString();
        }

        /// <summary>
        /// 產出單一 Label 的 Designer 片段。座標直接輸出腳本裡的數字。
        /// </summary>
        private static void AppendLabelDesigner(StringBuilder builder, ScriptField field, int tabIndex)
        {
            builder.AppendLine("            // ");
            builder.AppendLine("            // " + field.LabelName);
            builder.AppendLine("            // ");
            builder.AppendLine("            this." + field.LabelName + ".Location = new System.Drawing.Point(" + field.LabelBounds.X + ", " + field.LabelBounds.Y + ");");
            builder.AppendLine("            this." + field.LabelName + ".Name = \"" + field.LabelName + "\";");
            builder.AppendLine("            this." + field.LabelName + ".Size = new System.Drawing.Size(" + field.LabelBounds.Width + ", " + field.LabelBounds.Height + ");");
            builder.AppendLine("            this." + field.LabelName + ".TabIndex = " + tabIndex + ";");
            builder.AppendLine("            this." + field.LabelName + ".Text = " + Literal(field.LabelText) + ";");
            builder.AppendLine("            this." + field.LabelName + ".TextAlign = System.Drawing.ContentAlignment.MiddleRight;");
            if (!field.Visible) builder.AppendLine("            this." + field.LabelName + ".Visible = false;");
        }

        /// <summary>
        /// 產出單一輸入控制項的 Designer 片段。
        /// <para>
        /// <c>ReadOnly</c> 的欄位輸出 <c>Enabled = false</c>，<c>Visible</c> 只在 <c>false</c> 時輸出，
        /// 與 Visual Studio 只序列化非預設值的行為一致。
        /// 控制項本身一律產生：公開屬性要靠它存取值。
        /// </para>
        /// </summary>
        private static void AppendControlDesigner(StringBuilder builder, ScriptField field, int tabIndex)
        {
            var name = field.ControlName;

            builder.AppendLine("            // ");
            builder.AppendLine("            // " + name);
            builder.AppendLine("            // ");
            builder.AppendLine("            this." + name + ".Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) ");
            builder.AppendLine("            | System.Windows.Forms.AnchorStyles.Right)));");

            if (ScriptKind.Is(field.Kind, ScriptKind.Enum))
            {
                builder.AppendLine("            this." + name + ".DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;");
                builder.AppendLine("            this." + name + ".FormattingEnabled = true;");
                builder.AppendLine("            this." + name + ".Items.AddRange(new object[] {");
                for (var i = 0; i < field.Options.Count; i++)
                {
                    var separator = i == field.Options.Count - 1 ? "});" : ",";
                    builder.AppendLine("            " + field.EnumTypeName + "." + field.Options[i].Member + separator);
                }
            }
            else if (ScriptKind.Is(field.Kind, ScriptKind.Bool))
            {
                builder.AppendLine("            this." + name + ".AutoSize = false;");
                builder.AppendLine("            this." + name + ".Checked = " + BoolLiteral(field.Content) + ";");
                builder.AppendLine("            this." + name + ".CheckState = System.Windows.Forms.CheckState." + (ParseBool(field.Content) ? "Checked" : "Unchecked") + ";");
            }

            if (field.ReadOnly) builder.AppendLine("            this." + name + ".Enabled = false;");

            builder.AppendLine("            this." + name + ".Location = new System.Drawing.Point(" + field.ControlBounds.X + ", " + field.ControlBounds.Y + ");");

            if (IsNumeric(field))
            {
                if (ScriptKind.Is(field.Kind, ScriptKind.Double))
                {
                    builder.AppendLine("            this." + name + ".DecimalPlaces = " + PlacesOf(field) + ";");
                    builder.AppendLine("            this." + name + ".Increment = " + DecimalLiteral(IncrementOf(field)) + ";");
                }
                builder.AppendLine("            this." + name + ".Maximum = " + DecimalLiteral(BoundOf(field.Max, field, true)) + ";");
                builder.AppendLine("            this." + name + ".Minimum = " + DecimalLiteral(BoundOf(field.Min, field, false)) + ";");
            }

            builder.AppendLine("            this." + name + ".Name = \"" + name + "\";");
            builder.AppendLine("            this." + name + ".Size = new System.Drawing.Size(" + field.ControlBounds.Width + ", " + field.ControlBounds.Height + ");");
            builder.AppendLine("            this." + name + ".TabIndex = " + tabIndex + ";");

            if (ScriptKind.Is(field.Kind, ScriptKind.Enum))
            {
                builder.AppendLine("            this." + name + ".SelectedIndex = " + SelectedIndexOf(field) + ";");
            }
            else if (ScriptKind.Is(field.Kind, ScriptKind.Bool))
            {
                builder.AppendLine("            this." + name + ".Text = \"\";");
                builder.AppendLine("            this." + name + ".UseVisualStyleBackColor = true;");
            }
            else if (IsNumeric(field))
            {
                builder.AppendLine("            this." + name + ".Value = " + DecimalLiteral(ClampedValue(field)) + ";");
            }
            else
            {
                builder.AppendLine("            this." + name + ".Text = " + Literal(field.Content) + ";");
            }

            if (!field.Visible) builder.AppendLine("            this." + name + ".Visible = false;");

            builder.AppendLine("            this." + name + "." + EventNameOf(field) + " += new System.EventHandler(this." + HandlerNameOf(field) + ");");
        }

        /// <summary>
        /// 產生 <c>{SettingClassName}.cs</c>：各 enum 型別與 POCO。
        /// </summary>
        public static string GenerateSetting(GenerationScript script)
        {
            var builder = new StringBuilder();

            builder.AppendLine("namespace " + script.Namespace);
            builder.AppendLine("{");

            foreach (var field in script.Fields.Where(x => ScriptKind.Is(x.Kind, ScriptKind.Enum)))
            {
                builder.AppendLine("    /// <summary>");
                builder.AppendLine("    /// " + field.KeyName + " 的候選值。");
                builder.AppendLine("    /// </summary>");
                builder.AppendLine("    public enum " + field.EnumTypeName);
                builder.AppendLine("    {");
                for (var i = 0; i < field.Options.Count; i++)
                {
                    var option = field.Options[i];
                    var separator = i == field.Options.Count - 1 ? string.Empty : ",";
                    AppendSummary(builder, "        ", "ini 值 " + option.Value + "。");
                    builder.AppendLine("        " + option.Member + separator);
                    if (separator.Length > 0) builder.AppendLine();
                }
                builder.AppendLine("    }");
                builder.AppendLine();
            }

            AppendSummary(builder, "    ", string.IsNullOrWhiteSpace(script.SectionComment)
                ? script.SectionName + " 的設定值。"
                : script.SectionComment);
            builder.AppendLine("    public class " + script.SettingClassName);
            builder.AppendLine("    {");
            for (var i = 0; i < script.Fields.Count; i++)
            {
                var field = script.Fields[i];
                if (i > 0) builder.AppendLine();
                AppendSummary(builder, "        ", DescriptionOf(field));
                builder.AppendLine("        public " + ClrTypeOf(field) + " " + field.PropertyName + " { get; set; }");
            }
            builder.AppendLine("    }");
            builder.AppendLine("}");
            return builder.ToString();
        }

        /// <summary>
        /// 產生 <c>{BinderClassName}.cs</c>：讓 POCO 保持為控制項畫面的鏡像。
        /// </summary>
        public static string GenerateBinder(GenerationScript script)
        {
            var builder = new StringBuilder();
            var control = script.ControlClassName;
            var setting = script.SettingClassName;

            builder.AppendLine("using System;");
            builder.AppendLine();
            builder.AppendLine("namespace " + script.Namespace);
            builder.AppendLine("{");
            AppendSummary(builder, "    ", "在 " + control + " 與 " + setting + " 之間同步值。畫面是唯一的資料來源，內部的設定永遠是畫面的鏡像。");
            builder.AppendLine("    public class " + script.BinderClassName);
            builder.AppendLine("    {");
            builder.AppendLine("        private readonly " + control + " _view;");
            builder.AppendLine("        private readonly " + setting + " _setting = new " + setting + "();");
            builder.AppendLine();
            AppendSummary(builder, "        ", "綁定到指定的控制項，並以控制項目前的值作為初始設定。");
            builder.AppendLine("        public " + script.BinderClassName + "(" + control + " view)");
            builder.AppendLine("        {");
            builder.AppendLine("            _view = view ?? throw new ArgumentNullException(nameof(view));");
            foreach (var field in script.Fields)
            {
                builder.AppendLine("            _view." + field.PropertyName + "ValueChanged += On" + field.PropertyName + "ValueChanged;");
            }
            builder.AppendLine();
            builder.AppendLine("            PullFromView();");
            builder.AppendLine("        }");

            foreach (var field in script.Fields)
            {
                builder.AppendLine();
                builder.AppendLine("        private void On" + field.PropertyName + "ValueChanged(object sender, " + ClrTypeOf(field) + " value)");
                builder.AppendLine("        {");
                builder.AppendLine("            _setting." + field.PropertyName + " = value;");
                builder.AppendLine("        }");
            }

            builder.AppendLine();
            AppendSummary(builder, "        ", "目前設定的複本。修改取得的複本不會影響畫面；要套用請整個指定回來。\n"
                + "指定時任一欄位被畫面拒絕，畫面還原成指定前的值並拋出例外。");
            builder.AppendLine("        public " + setting + " Setting");
            builder.AppendLine("        {");
            builder.AppendLine("            get => Copy(_setting);");
            builder.AppendLine("            set");
            builder.AppendLine("            {");
            builder.AppendLine("                if (value == null)");
            builder.AppendLine("                {");
            builder.AppendLine("                    throw new ArgumentNullException(nameof(value));");
            builder.AppendLine("                }");
            builder.AppendLine();
            builder.AppendLine("                var previous = Copy(_setting);");
            builder.AppendLine("                try");
            builder.AppendLine("                {");
            builder.AppendLine("                    PushToView(value);");
            builder.AppendLine("                }");
            builder.AppendLine("                catch");
            builder.AppendLine("                {");
            builder.AppendLine("                    PushToView(previous);");
            builder.AppendLine("                    throw;");
            builder.AppendLine("                }");
            builder.AppendLine("                finally");
            builder.AppendLine("                {");
            builder.AppendLine("                    PullFromView();");
            builder.AppendLine("                }");
            builder.AppendLine("            }");
            builder.AppendLine("        }");

            foreach (var field in script.Fields)
            {
                builder.AppendLine();
                AppendSummary(builder, "        ", DescriptionOf(field));
                builder.AppendLine("        public " + ClrTypeOf(field) + " " + field.PropertyName);
                builder.AppendLine("        {");
                builder.AppendLine("            get => _setting." + field.PropertyName + ";");
                builder.AppendLine("            set");
                builder.AppendLine("            {");
                builder.AppendLine("                _view." + field.PropertyName + " = value;");
                builder.AppendLine("                _setting." + field.PropertyName + " = _view." + field.PropertyName + ";");
                builder.AppendLine("            }");
                builder.AppendLine("        }");
            }

            builder.AppendLine();
            builder.AppendLine("        private void PushToView(" + setting + " setting)");
            builder.AppendLine("        {");
            foreach (var field in script.Fields)
            {
                builder.AppendLine("            _view." + field.PropertyName + " = setting." + field.PropertyName + ";");
            }
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        private void PullFromView()");
            builder.AppendLine("        {");
            foreach (var field in script.Fields)
            {
                builder.AppendLine("            _setting." + field.PropertyName + " = _view." + field.PropertyName + ";");
            }
            builder.AppendLine("        }");
            builder.AppendLine();
            builder.AppendLine("        private static " + setting + " Copy(" + setting + " setting)");
            builder.AppendLine("        {");
            builder.AppendLine("            return new " + setting);
            builder.AppendLine("            {");
            foreach (var field in script.Fields)
            {
                builder.AppendLine("                " + field.PropertyName + " = setting." + field.PropertyName + ",");
            }
            builder.AppendLine("            };");
            builder.AppendLine("        }");
            builder.AppendLine("    }");
            builder.AppendLine("}");
            return builder.ToString();
        }

        /// <summary>
        /// 取欄位對應的 CLR 型別名，用於各產出檔的屬性、事件與方法簽章。
        /// </summary>
        private static string ClrTypeOf(ScriptField field)
        {
            if (ScriptKind.Is(field.Kind, ScriptKind.Enum)) return field.EnumTypeName;
            if (ScriptKind.Is(field.Kind, ScriptKind.Bool)) return "bool";
            if (ScriptKind.Is(field.Kind, ScriptKind.Int)) return "int";
            if (ScriptKind.Is(field.Kind, ScriptKind.Double)) return "double";
            return "string";
        }

        /// <summary>
        /// 繼承自 <c>UserControl</c>（含 <c>object</c>）的無參數 <c>Get…()</c> 方法名，去掉 <c>Get</c> 前綴。
        /// 欄位的 Get 方法與它們同名時必須加 <c>new</c>，否則會出現 CS0108 警告。
        /// </summary>
        private static readonly string[] _inheritedGetters = { "Type", "HashCode", "ContainerControl", "AutoSizeMode", "TopLevel" };

        /// <summary>
        /// 欄位的 Set/Get 方法簽章若與 <c>UserControl</c> 繼承來的成員相同，回傳 <c>"new "</c>；否則回傳空字串。
        /// </summary>
        /// <param name="field">所屬欄位。</param>
        /// <param name="verb"><c>"Get"</c> 或 <c>"Set"</c>。</param>
        private static string NewModifier(ScriptField field, string verb)
        {
            if (verb == "Get")
                return _inheritedGetters.Contains(field.PropertyName, StringComparer.Ordinal) ? "new " : string.Empty;

            // Control.SetTopLevel(bool) 是唯一與單一 bool 參數同簽章的繼承 Set 方法。
            return field.PropertyName == "TopLevel" && ScriptKind.Is(field.Kind, ScriptKind.Bool) ? "new " : string.Empty;
        }

        /// <summary>
        /// 取欄位對應的 WinForms 控制項型別名。
        /// </summary>
        private static string WinFormsTypeOf(ScriptField field)
        {
            if (ScriptKind.Is(field.Kind, ScriptKind.Enum)) return "System.Windows.Forms.ComboBox";
            if (ScriptKind.Is(field.Kind, ScriptKind.Bool)) return "System.Windows.Forms.CheckBox";
            if (IsNumeric(field)) return "System.Windows.Forms.NumericUpDown";
            return "System.Windows.Forms.TextBox";
        }

        /// <summary>
        /// 產出「把值寫進控制項」的那一行程式碼。
        /// </summary>
        private static string AssignToControl(ScriptField field)
        {
            if (ScriptKind.Is(field.Kind, ScriptKind.Enum)) return field.ControlName + ".SelectedItem = value";
            if (ScriptKind.Is(field.Kind, ScriptKind.Bool)) return field.ControlName + ".Checked = value";
            if (ScriptKind.Is(field.Kind, ScriptKind.Int)) return field.ControlName + ".Value = value";
            if (ScriptKind.Is(field.Kind, ScriptKind.Double)) return field.ControlName + ".Value = (decimal)value";
            return field.ControlName + ".Text = value";
        }

        /// <summary>
        /// 產出「從控制項讀值」的運算式。
        /// </summary>
        private static string ReadFromControl(ScriptField field)
        {
            if (ScriptKind.Is(field.Kind, ScriptKind.Enum)) return field.ControlName + ".SelectedItem is " + field.EnumTypeName + " v ? v : default(" + field.EnumTypeName + ")";
            if (ScriptKind.Is(field.Kind, ScriptKind.Bool)) return field.ControlName + ".Checked";
            if (ScriptKind.Is(field.Kind, ScriptKind.Int)) return "(int)" + field.ControlName + ".Value";
            if (ScriptKind.Is(field.Kind, ScriptKind.Double)) return "(double)" + field.ControlName + ".Value";
            return field.ControlName + ".Text";
        }

        /// <summary>
        /// 取 Enum 欄位目前值在候選清單中的位置。找不到時退回第一項。
        /// </summary>
        private static int SelectedIndexOf(ScriptField field)
        {
            for (var i = 0; i < field.Options.Count; i++)
            {
                if (string.Equals(field.Options[i].Value, field.Content, StringComparison.Ordinal)) return i;
            }
            return 0;
        }

        /// <summary>
        /// 是否為走 NumericUpDown 的數值欄位（Int 或 Double）。
        /// </summary>
        private static bool IsNumeric(ScriptField field)
        {
            return ScriptKind.Is(field.Kind, ScriptKind.Int) || ScriptKind.Is(field.Kind, ScriptKind.Double);
        }

        /// <summary>
        /// 取小數位數，並夾在 NumericUpDown 接受的範圍內。
        /// </summary>
        private static int PlacesOf(ScriptField field)
        {
            if (field.DecimalPlaces < 0) return 0;
            return field.DecimalPlaces > 15 ? 15 : field.DecimalPlaces;
        }

        /// <summary>
        /// 依小數位數決定 NumericUpDown 的 <c>Increment</c>，例 2 位 → <c>0.01</c>。
        /// </summary>
        private static decimal IncrementOf(ScriptField field)
        {
            var increment = 1m;
            for (var i = 0; i < PlacesOf(field); i++) increment /= 10m;
            return increment;
        }

        /// <summary>
        /// 把腳本的邊界換成 decimal。<c>null</c> 代表無界，依型別退回安全的極值。
        /// <para>
        /// 不用 <c>decimal.MinValue</c> / <c>MaxValue</c>：那時 NumericUpDown 的上下鍵一按就會溢位。
        /// </para>
        /// </summary>
        /// <param name="value">腳本裡的邊界值。</param>
        /// <param name="field">所屬欄位，用來決定退回哪一組極值。</param>
        /// <param name="upper">取上限時為 <c>true</c>。</param>
        private static decimal BoundOf(double? value, ScriptField field, bool upper)
        {
            var fallback = ScriptKind.Is(field.Kind, ScriptKind.Int)
                ? upper ? int.MaxValue : int.MinValue
                : upper ? ScriptDefaults.UnboundedNumeric : -ScriptDefaults.UnboundedNumeric;

            if (!value.HasValue || double.IsNaN(value.Value) || double.IsInfinity(value.Value)) return fallback;
            if (value.Value <= (double)-ScriptDefaults.UnboundedNumeric) return -ScriptDefaults.UnboundedNumeric;
            if (value.Value >= (double)ScriptDefaults.UnboundedNumeric) return ScriptDefaults.UnboundedNumeric;
            return (decimal)value.Value;
        }

        /// <summary>
        /// 取數值欄位夾在 Min/Max 之間的目前值。NumericUpDown 的初始值不能超出範圍。
        /// </summary>
        private static decimal ClampedValue(ScriptField field)
        {
            var min = BoundOf(field.Min, field, false);
            var max = BoundOf(field.Max, field, true);
            if (min > max) return min;

            if (!decimal.TryParse(field.Content, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal content))
                content = 0;
            if (content < min) content = min;
            if (content > max) content = max;
            return content;
        }

        /// <summary>
        /// 產出 decimal 的 Designer 慣用寫法，與 Visual Studio 自己產的形式一致。
        /// </summary>
        private static string DecimalLiteral(decimal value)
        {
            var bits = decimal.GetBits(value);
            return string.Format("new decimal(new int[] {{{0}, {1}, {2}, {3}}})", bits[0], bits[1], bits[2], bits[3]);
        }

        /// <summary>
        /// 產出 float 字面值（固定使用 InvariantCulture），例 <c>9F</c>、<c>6.5F</c>。
        /// </summary>
        private static string FloatLiteral(float value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture) + "F";
        }

        /// <summary>
        /// 產出 bool 的字面值。
        /// </summary>
        private static string BoolLiteral(string content)
        {
            return ParseBool(content) ? "true" : "false";
        }

        /// <summary>
        /// 解析布林內容，無法解析時視為 false。
        /// </summary>
        private static bool ParseBool(string content)
        {
            ScriptValidator.TryParseBool(content, out bool value);
            return value;
        }

        /// <summary>
        /// 產出 XML 文件註解的 <c>&lt;summary&gt;</c> 區塊。
        /// <para>
        /// <c>&lt;summary&gt;</c> 與 <c>&lt;/summary&gt;</c> 各占一行；空行略過。只有一行時直接輸出，
        /// 多行時每行各包一組 <c>&lt;para&gt;</c>（IntelliSense 才會分行顯示），保留原本的行序。並逸出 <c>&amp;</c>、<c>&lt;</c>、<c>&gt;</c>（ini 說明常含 <c>&lt;KEY&gt;</c> 之類的字樣）。
        /// </para>
        /// </summary>
        /// <param name="builder">輸出目標。</param>
        /// <param name="indent">註解前的縮排。</param>
        /// <param name="text">註解內容，可為多行。</param>
        private static void AppendSummary(StringBuilder builder, string indent, string text)
        {
            builder.AppendLine(indent + "/// <summary>");

            // 1. 先過濾並收集所有非空白的有效行
            var validLines = new List<string>();
            foreach (var line in (text ?? string.Empty).Split(new[] { "\r\n", "\n" }, StringSplitOptions.None))
            {
                var trimmed = line.Trim();
                if (trimmed.Length > 0)
                {
                    validLines.Add(trimmed);
                }
            }

            // 2. 判斷行數，決定是否加上 <para>
            if (validLines.Count == 1)
            {
                // 只有一行：直接輸出
                builder.AppendLine(indent + "/// " + EscapeXml(validLines[0]));
            }
            else
            {
                // 多行：每一行都用 <para> 包起來
                foreach (var line in validLines)
                {
                    builder.AppendLine(indent + "/// <para>" + EscapeXml(line) + "</para>");
                }
            }

            builder.AppendLine(indent + "/// </summary>");
        }

        /// <summary>
        /// 逸出 XML 文件註解中的特殊字元。
        /// </summary>
        private static string EscapeXml(string text)
        {
            return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        /// <summary>
        /// 把字串包成 C# 字面值，逸出反斜線、雙引號與換行。
        /// </summary>
        private static string Literal(string text)
        {
            if (text == null) return "\"\"";

            var builder = new StringBuilder("\"");
            foreach (var c in text)
            {
                switch (c)
                {
                    case '\\': builder.Append("\\\\"); break;
                    case '"': builder.Append("\\\""); break;
                    case '\r': builder.Append("\\r"); break;
                    case '\n': builder.Append("\\n"); break;
                    case '\t': builder.Append("\\t"); break;
                    default: builder.Append(c); break;
                }
            }
            builder.Append("\"");
            return builder.ToString();
        }
    }
}