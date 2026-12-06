using IniUiGenerator.Core.IniConfig;
using IniUiGenerator.Core.Models;
using System.Drawing;
using System.Linq;

namespace IniUiGenerator.Core.Scripting
{
    /// <summary>
    /// 把 <see cref="ConfigSection"/>（即 Config 分頁當下內容）加上 Namespace / BaseName，
    /// 推導成自足的 <see cref="GenerationScript"/>。
    /// <para>
    /// 這裡是<b>唯一</b>呼叫 <see cref="NamingHelper"/> 與 <see cref="LayoutMetrics"/> 的地方。
    /// 推導完的識別字與座標會寫死進腳本，之後就是字面值。
    /// </para>
    /// </summary>
    public static class ScriptBuilder
    {
        /// <summary>小數位數上限。再多也不會有人看，且 NumericUpDown 會變得難用。</summary>
        private const int MaxDecimalPlaces = 6;

        /// <summary>
        /// 建立腳本。
        /// </summary>
        /// <param name="model">來源資料，取自 Config 分頁當下內容。</param>
        /// <param name="ns">產出程式碼的 namespace。</param>
        /// <param name="baseName">命名基底，由它推導各類別名與各 enum 型別名。</param>
        /// <param name="labelFont">量測 Label 寬度用的字型。</param>
        /// <param name="embedFont">為 <c>true</c> 時把字型與 AutoScale 尺寸寫進腳本，產碼時會輸出 Font。</param>
        /// <returns>可直接餵給 Preview 與 Generator 的腳本。</returns>
        public static GenerationScript Build(ConfigSection model, string ns, string baseName, Font labelFont, bool embedFont = false)
        {
            var script = new GenerationScript
            {
                SchemaVersion = GenerationScript.CurrentSchemaVersion,
                Namespace = ns,
                BaseName = baseName,
                SectionName = model.Name,
                SectionComment = model.Comment,
                ControlClassName = baseName + "Control",
                BinderClassName = baseName + "Binder",
                SettingClassName = baseName
            };

            foreach (var key in model.Items)
            {
                script.Fields.Add(BuildField(key, baseName));
            }

            ApplyLayout(script, labelFont);
            if (embedFont)
            {
                var scale = LayoutMetrics.MeasureAutoScaleDimensions(labelFont);
                script.Layout.Font = new ScriptFont
                {
                    Name = labelFont.Name,
                    Size = labelFont.SizeInPoints,
                    AutoScaleWidth = scale.Width,
                    AutoScaleHeight = scale.Height
                };
            }
            return script;
        }

        /// <summary>
        /// 推導單一欄位的識別字與內容。座標留給 <see cref="ApplyLayout"/> 填。
        /// <para>
        /// <c>LabelText</c> 優先用 <see cref="ConfigData.Name"/>（來自註解結構的 <c>; Name:</c>），
        /// 沒寫才退回 Key 拆詞。
        /// </para>
        /// </summary>
        private static ScriptField BuildField(ConfigData key, string baseName)
        {
            var identifier = NamingHelper.ToSafeIdentifier(key.Key);

            var field = new ScriptField
            {
                KeyName = key.Key,
                Kind = key.Kind.ToString(),
                PropertyName = identifier,
                LabelName = "lbl" + identifier,
                LabelText = string.IsNullOrEmpty(key.Name) ? NamingHelper.ToDisplayText(key.Key) : key.Name,
                ControlName = NamingHelper.PrefixOf(key.Kind) + identifier,
                Description = key.Description ?? string.Empty,
                Content = key.ValueText,
                Visible = key.Visible,
                ReadOnly = key.ReadOnly
            };

            // 無界寫 null：JSON 沒有 Infinity 字面值，寫了就讀不回來。
            if (key is ConfigInt intKey)
            {
                field.Min = intKey.Min;
                field.Max = intKey.Max;
            }
            else if (key is ConfigDouble doubleKey)
            {
                field.Min = doubleKey.Min;
                field.Max = doubleKey.Max;
                field.DecimalPlaces = DecimalPlacesOf(doubleKey.ValueText);
            }
            else if (key is ConfigEnum enumKey)
            {
                field.EnumTypeName = NamingHelper.ToUpperSnakeCase(baseName) + "_" + NamingHelper.ToUpperSnakeCase(identifier);
                field.Options = enumKey.Options
                    .Select(x => new ScriptEnumOption { Value = x.Value, Member = NamingHelper.ToSafeIdentifier(x.Value) })
                    .ToList();
            }

            return field;
        }

        /// <summary>
        /// 由數值字面值推小數位數，例 <c>3.14</c> → <c>2</c>。
        /// 沒有小數點時回傳 1（NumericUpDown 若給 0 位就等於退化成整數框）。
        /// </summary>
        private static int DecimalPlacesOf(string content)
        {
            if (string.IsNullOrEmpty(content)) return 1;

            var text = content.Trim();
            var dot = text.IndexOf('.');
            if (dot < 0) return 1;

            var digits = text.Skip(dot + 1).TakeWhile(char.IsDigit).Count();
            if (digits < 1) return 1;
            return digits > MaxDecimalPlaces ? MaxDecimalPlaces : digits;
        }

        /// <summary>
        /// 算出 Label 寬、GroupBox 尺寸與每一列的座標，全部寫進腳本。
        /// <para>
        /// <see cref="ScriptField.Visible"/> 為 <c>false</c> 的列<b>不佔位</b>：Label 寬只量可見列，
        /// 隱藏列拿「下一個可見列會放的位置」當座標但不往下推，GroupBox 高度也只算可見列。
        /// </para>
        /// </summary>
        private static void ApplyLayout(GenerationScript script, Font labelFont)
        {
            var labelWidth = LayoutMetrics.MeasureLabelWidth(
                script.Fields.Where(x => x.Visible).Select(x => x.LabelText), labelFont);
            var contentTop = LayoutMetrics.MeasureContentTop(labelFont);
            var ctrlLeft = LayoutMetrics.CtrlLeft(labelWidth);

            var heights = script.Fields
                .Select(x => LayoutMetrics.NaturalHeight(ParseKind(x.Kind), labelFont))
                .ToList();
            var maxHeight = script.Fields
                .Select((x, i) => x.Visible ? heights[i] : 0)
                .DefaultIfEmpty(0)
                .Max();

            // Label 以固定列距往下排，控制項再對齊同列 Label 的中線。
            var rowPitch = LayoutMetrics.MeasureRowPitch(maxHeight);
            var labelTop = LayoutMetrics.FirstLabelTop(contentTop, maxHeight);
            var lastCtrlBottom = labelTop;

            for (var i = 0; i < script.Fields.Count; i++)
            {
                var field = script.Fields[i];
                var ctrlHeight = heights[i];
                var ctrlTop = LayoutMetrics.CtrlTop(labelTop, ctrlHeight);

                field.ControlBounds = new ScriptBounds
                {
                    X = ctrlLeft,
                    Y = ctrlTop,
                    Width = LayoutMetrics.CtrlWidth,
                    Height = ctrlHeight
                };

                field.LabelBounds = new ScriptBounds
                {
                    X = LayoutMetrics.Pad,
                    Y = labelTop,
                    Width = labelWidth,
                    Height = LayoutMetrics.LabelHeight
                };

                if (!field.Visible) continue;

                lastCtrlBottom = ctrlTop + ctrlHeight;
                labelTop += rowPitch;
            }

            var groupBoxSize = LayoutMetrics.MeasureGroupBox(labelWidth, lastCtrlBottom);

            script.Layout = new ScriptLayout
            {
                Pad = LayoutMetrics.Pad,
                LabelGap = LayoutMetrics.LabelGap,
                CtrlWidth = LayoutMetrics.CtrlWidth,
                LabelHeight = LayoutMetrics.LabelHeight,
                RowMargin = rowPitch - LayoutMetrics.LabelHeight,
                TopMargin = LayoutMetrics.TopMargin,
                ContentTop = contentTop,
                LabelWidth = labelWidth,
                GroupBoxName = NamingHelper.ToControlName("gbx", script.SectionName),
                GroupBoxText = script.SectionName,
                GroupBoxWidth = groupBoxSize.Width,
                GroupBoxHeight = groupBoxSize.Height
            };
        }

        /// <summary>
        /// 把腳本裡的型別字串轉回 <see cref="ConfigKind"/>，供量測自然高度使用。
        /// 無法辨識時退回 <see cref="ConfigKind.Text"/>。
        /// </summary>
        private static ConfigKind ParseKind(string kind)
        {
            return System.Enum.TryParse(kind, true, out ConfigKind result) ? result : ConfigKind.Text;
        }
    }
}