using GroupBoxGenerator.Models;
using System.Drawing;
using System.Linq;

namespace GroupBoxGenerator.Scripting
{
    /// <summary>
    /// 把 <see cref="SectionModel"/>（即 Config 分頁當下內容）加上 Namespace / BaseName，
    /// 推導成自足的 <see cref="GenerationScript"/>。
    /// <para>
    /// 這裡是<b>唯一</b>呼叫 <see cref="NamingHelper"/> 與 <see cref="LayoutMetrics"/> 的地方。
    /// 推導完的識別字與座標會寫死進腳本，之後就是字面值。
    /// </para>
    /// </summary>
    public static class ScriptBuilder
    {
        /// <summary>
        /// 建立腳本。
        /// </summary>
        /// <param name="model">來源資料，取自 Config 分頁當下內容。</param>
        /// <param name="ns">產出程式碼的 namespace。</param>
        /// <param name="baseName">命名基底，由它推導各類別名與各 enum 型別名。</param>
        /// <param name="labelFont">量測 Label 寬度用的字型。</param>
        /// <returns>可直接餵給 Preview 與 Generator 的腳本。</returns>
        public static GenerationScript Build(SectionModel model, string ns, string baseName, Font labelFont)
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

            foreach (var key in model.Keys)
            {
                script.Fields.Add(BuildField(key, baseName));
            }

            ApplyLayout(script, labelFont);
            return script;
        }

        /// <summary>
        /// 推導單一欄位的識別字與內容。座標留給 <see cref="ApplyLayout"/> 填。
        /// <para>
        /// <c>LabelText</c> 優先用 <see cref="KeyModel.Name"/>（來自註解結構的 <c>; Name:</c>），
        /// 沒寫才退回 KeyName 拆詞。
        /// </para>
        /// </summary>
        private static ScriptField BuildField(KeyModel key, string baseName)
        {
            var identifier = NamingHelper.ToSafeIdentifier(key.KeyName);

            var field = new ScriptField
            {
                KeyName = key.KeyName,
                Kind = key.Kind.ToString(),
                PropertyName = identifier,
                LabelName = "lbl" + identifier,
                LabelText = string.IsNullOrEmpty(key.Name) ? NamingHelper.ToDisplayText(key.KeyName) : key.Name,
                ControlName = NamingHelper.PrefixOf(key.Kind) + identifier,
                Description = key.Description ?? string.Empty,
                Content = key.Content ?? string.Empty,
                Visible = key.Visible,
                ReadOnly = key.ReadOnly
            };

            if (KindRules.UsesRange(key.Kind))
            {
                // 無界不寫 ±Infinity 而寫 null：JSON 沒有 Infinity 字面值，寫了就讀不回來。
                field.Min = KindRules.IsDefaultMin(key.Kind, key.Min) && double.IsInfinity(key.Min)
                    ? (double?)null : key.Min;
                field.Max = KindRules.IsDefaultMax(key.Kind, key.Max) && double.IsInfinity(key.Max)
                    ? (double?)null : key.Max;
            }

            if (KindRules.UsesDecimals(key.Kind))
            {
                field.DecimalPlaces = KindRules.DecimalPlacesOf(key.Content);
            }

            if (key.Kind == ValueKind.Enum)
            {
                field.EnumTypeName = NamingHelper.ToUpperSnakeCase(baseName) + "_" + NamingHelper.ToUpperSnakeCase(identifier);
                field.Options = key.Options
                    .Select(x => new ScriptEnumOption { Value = x, Member = NamingHelper.ToSafeIdentifier(x) })
                    .ToList();
            }

            return field;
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
        /// 把腳本裡的型別字串轉回 <see cref="ValueKind"/>，供量測自然高度使用。
        /// 無法辨識時退回 <see cref="ValueKind.Text"/>。
        /// </summary>
        private static ValueKind ParseKind(string kind)
        {
            return System.Enum.TryParse(kind, true, out ValueKind result) ? result : ValueKind.Text;
        }
    }
}