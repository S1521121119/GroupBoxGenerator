using IniUiGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace IniUiGenerator.Core.Scripting
{
    /// <summary>
    /// 驗證 <see cref="GenerationScript"/>。載入腳本時與產碼前各跑一次。
    /// <para>
    /// 這組驗證假設腳本可能是人手改過的，因此比屬性表那組更嚴：
    /// 多了識別字合法性與重名檢查。
    /// </para>
    /// </summary>
    public static class ScriptValidator
    {
        /// <summary>
        /// 驗證腳本。
        /// </summary>
        /// <param name="script">待驗證的腳本，可為 <c>null</c>。</param>
        /// <param name="errors">回傳所有不通過的項目，呼叫端負責寫 Log。</param>
        /// <returns>全數通過時為 <c>true</c>。</returns>
        public static bool Validate(GenerationScript script, out IList<string> errors)
        {
            errors = new List<string>();

            if (script == null)
            {
                errors.Add("script is null");
                return false;
            }

            ValidateHeader(script, errors);
            ValidateFields(script, errors);
            ValidateMemberNames(script, errors);

            return errors.Count == 0;
        }

        /// <summary><c>UserControl</c> 的 public／protected 成員名（含繼承），產出的控制項不得與它們撞名。</summary>
        private static readonly HashSet<string> _controlMemberNames = new HashSet<string>(
            typeof(UserControl)
                .GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy)
                .Where(IsVisibleToDerived)
                .Select(x => x.Name),
            StringComparer.Ordinal);

        /// <summary>產出的 Binder 與 POCO 自有或繼承自 <c>object</c> 的成員名；<c>System</c> 則會遮蔽 Designer 裡的命名空間。</summary>
        private static readonly string[] _binderMemberNames =
        {
            "System", "Setting", "PushToView", "PullFromView", "Copy", "_view", "_setting",
            "Equals", "GetHashCode", "GetType", "ToString", "MemberwiseClone", "Finalize", "ReferenceEquals"
        };

        /// <summary>
        /// 成員是否看得到（衍生類別會被遮蔽）。private 與 internal 的繼承成員不影響產出的程式碼。
        /// </summary>
        private static bool IsVisibleToDerived(MemberInfo member)
        {
            switch (member)
            {
                case FieldInfo field:
                    return field.IsPublic || field.IsFamily || field.IsFamilyOrAssembly;

                case MethodBase method:
                    return method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;

                case PropertyInfo property:
                    return property.GetAccessors(true).Any(IsVisibleToDerived);

                case EventInfo info:
                    return IsVisibleToDerived(info.GetAddMethod(true));

                case Type type:
                    return type.IsNestedPublic || type.IsNestedFamily || type.IsNestedFamORAssem;

                default:
                    return false;
            }
        }

        /// <summary>
        /// 檢查產出的成員名：不得與 <c>UserControl</c> 或 Binder 的成員、各類別名撞名，彼此也不得重複。
        /// </summary>
        private static void ValidateMemberNames(GenerationScript script, IList<string> errors)
        {
            if (script.Fields == null) return;

            var classNames = new[] { script.ControlClassName, script.BinderClassName, script.SettingClassName };
            var generated = new HashSet<string>(StringComparer.Ordinal);
            if (script.Layout != null && !string.IsNullOrEmpty(script.Layout.GroupBoxName)) generated.Add(script.Layout.GroupBoxName);

            foreach (var field in script.Fields)
            {
                if (field == null || string.IsNullOrEmpty(field.PropertyName)) continue;

                var name = field.PropertyName;
                var tag = string.Format("field '{0}'", string.IsNullOrEmpty(field.KeyName) ? name : field.KeyName);

                foreach (var member in new[] { name, name + "ValueChanged", "On" + name + "ValueChanged" })
                {
                    if (_controlMemberNames.Contains(member))
                        errors.Add(string.Format("{0}: member '{1}' collides with a UserControl member; change PropertyName", tag, member));
                }

                if (!_controlMemberNames.Contains(name) && _binderMemberNames.Contains(name, StringComparer.Ordinal))
                    errors.Add(string.Format("{0}: PropertyName '{1}' collides with a Binder member", tag, name));

                if (classNames.Contains(name, StringComparer.Ordinal))
                    errors.Add(string.Format("{0}: PropertyName '{1}' is the same as a generated class name", tag, name));

                // 同一個控制項類別裡的所有產出成員名必須彼此不同（例：key「A」與「GetA」）。
                var members = new[]
                {
                    name, "Set" + name, "Get" + name, name + "ValueChanged", "On" + name + "ValueChanged",
                    field.LabelName, field.ControlName
                };
                foreach (var member in members)
                {
                    RequireUnique(generated, member, tag + " generated member", errors);
                }
            }
        }

        /// <summary>
        /// 驗證版本號、namespace 與各類別名。
        /// </summary>
        private static void ValidateHeader(GenerationScript script, IList<string> errors)
        {
            if (script.SchemaVersion != GenerationScript.CurrentSchemaVersion)
            {
                errors.Add(string.Format("SchemaVersion {0} not supported (expected {1})",
                    script.SchemaVersion, GenerationScript.CurrentSchemaVersion));
            }

            RequireNamespace(script.Namespace, "Namespace", errors);
            RequireIdentifier(script.BaseName, "BaseName", errors);
            RequireIdentifier(script.ControlClassName, "ControlClassName", errors);
            RequireIdentifier(script.BinderClassName, "BinderClassName", errors);
            RequireIdentifier(script.SettingClassName, "SettingClassName", errors);

            if (script.Layout == null)
            {
                errors.Add("Layout is missing");
            }
            else if (!NamingHelper.IsValidIdentifier(script.Layout.GroupBoxName))
            {
                errors.Add(string.Format("Layout.GroupBoxName '{0}' is not a valid identifier",
                    script.Layout.GroupBoxName ?? string.Empty));
            }

            var font = script.Layout?.Font;
            if (font != null &&
                (string.IsNullOrWhiteSpace(font.Name) || !(font.Size > 0f) ||
                 !(font.AutoScaleWidth > 0f) || !(font.AutoScaleHeight > 0f)))
            {
                errors.Add("Layout.Font requires a non-empty Name and positive Size and AutoScale dimensions");
            }
        }

        /// <summary>
        /// 驗證欄位清單：識別字合法性、全域重名、以及各型別的專屬規則。
        /// </summary>
        private static void ValidateFields(GenerationScript script, IList<string> errors)
        {
            if (script.Fields == null || script.Fields.Count == 0)
            {
                errors.Add("Fields is empty");
                return;
            }

            var propertyNames = new HashSet<string>(StringComparer.Ordinal);
            var controlNames = new HashSet<string>(StringComparer.Ordinal);
            var labelNames = new HashSet<string>(StringComparer.Ordinal);

            for (var i = 0; i < script.Fields.Count; i++)
            {
                var field = script.Fields[i];
                if (field == null)
                {
                    errors.Add(string.Format("field #{0} is null", i));
                    continue;
                }

                var tag = string.Format("field '{0}'",
                    string.IsNullOrEmpty(field.KeyName) ? "#" + i : field.KeyName);

                RequireIdentifier(field.PropertyName, tag + " PropertyName", errors);
                RequireIdentifier(field.LabelName, tag + " LabelName", errors);
                RequireIdentifier(field.ControlName, tag + " ControlName", errors);

                RequireUnique(propertyNames, field.PropertyName, tag + " PropertyName", errors);
                RequireUnique(labelNames, field.LabelName, tag + " LabelName", errors);
                RequireUnique(controlNames, field.ControlName, tag + " ControlName", errors);

                if (field.LabelBounds == null) errors.Add(tag + ": LabelBounds is missing");
                if (field.ControlBounds == null) errors.Add(tag + ": ControlBounds is missing");

                ValidateKind(field, tag, errors);
            }
        }

        /// <summary>
        /// 依 <see cref="ScriptField.Kind"/> 套用該型別的專屬規則。
        /// </summary>
        private static void ValidateKind(ScriptField field, string tag, IList<string> errors)
        {
            if (!ScriptKind.All.Any(x => ScriptKind.Is(field.Kind, x)))
            {
                errors.Add(string.Format("{0}: Kind '{1}' is not one of Text/Int/Double/Bool/Enum",
                    tag, field.Kind ?? string.Empty));
                return;
            }

            if (ScriptKind.Is(field.Kind, ScriptKind.Enum))
            {
                ValidateEnumField(field, tag, errors);
            }
            else if (ScriptKind.Is(field.Kind, ScriptKind.Int))
            {
                ValidateNumericField(field, tag, true, errors);
            }
            else if (ScriptKind.Is(field.Kind, ScriptKind.Double))
            {
                ValidateNumericField(field, tag, false, errors);
            }
            else if (ScriptKind.Is(field.Kind, ScriptKind.Bool))
            {
                if (!TryParseBool(field.Content, out bool parsed))
                {
                    errors.Add(string.Format("{0}: Content '{1}' is not a valid bool",
                        tag, field.Content ?? string.Empty));
                }
            }
        }

        /// <summary>
        /// Enum 欄位：型別名與成員名須合法、成員不得重複、Content 須落在候選值之中。
        /// </summary>
        private static void ValidateEnumField(ScriptField field, string tag, IList<string> errors)
        {
            if (!NamingHelper.IsValidIdentifier(field.EnumTypeName))
            {
                errors.Add(string.Format("{0}: EnumTypeName '{1}' is not a valid identifier",
                    tag, field.EnumTypeName ?? string.Empty));
            }

            if (field.Options == null || field.Options.Count == 0)
            {
                errors.Add(tag + ": Kind is Enum but Options is empty");
                return;
            }

            var members = new HashSet<string>(StringComparer.Ordinal);
            foreach (var option in field.Options)
            {
                if (option == null)
                {
                    errors.Add(tag + ": Options contains a null entry");
                    continue;
                }

                if (string.IsNullOrEmpty(option.Value))
                {
                    errors.Add(tag + ": Options contains an entry with an empty Value");
                }

                if (!NamingHelper.IsValidIdentifier(option.Member))
                {
                    errors.Add(string.Format("{0}: enum member '{1}' is not a valid identifier",
                        tag, option.Member ?? string.Empty));
                }
                else
                {
                    RequireUnique(members, option.Member, tag + " enum member", errors);
                }
            }

            var hasContent = field.Options.Any(x => x != null && string.Equals(x.Value, field.Content, StringComparison.Ordinal));
            if (!hasContent)
            {
                errors.Add(string.Format("{0}: Content '{1}' not in Options", tag, field.Content ?? string.Empty));
            }
        }

        /// <summary>
        /// 數值欄位：Min 不得大於 Max，Content 須為合法數值且落在範圍內。
        /// <para>
        /// <c>Min</c> / <c>Max</c> 為 <c>null</c> 代表該側無界，不算錯；
        /// Int 的無界慣例是寫出 int 極值，Double 則是留 <c>null</c>。
        /// </para>
        /// </summary>
        /// <param name="field">待驗證的欄位。</param>
        /// <param name="tag">錯誤訊息用的欄位標籤。</param>
        /// <param name="integerOnly">為 <c>true</c> 時 Content 還須是合法 int。</param>
        /// <param name="errors">錯誤清單。</param>
        private static void ValidateNumericField(ScriptField field, string tag, bool integerOnly, IList<string> errors)
        {
            var min = field.Min ?? double.NegativeInfinity;
            var max = field.Max ?? double.PositiveInfinity;

            if (min > max)
            {
                errors.Add(string.Format("{0}: Min {1} is greater than Max {2}",
                    tag, Format(min), Format(max)));
            }

            if (integerOnly)
            {
                if (!int.TryParse(field.Content, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                {
                    errors.Add(string.Format("{0}: Content '{1}' is not a valid int", tag, field.Content ?? string.Empty));
                    return;
                }
            }
            else if (field.DecimalPlaces < 0 || field.DecimalPlaces > 15)
            {
                errors.Add(string.Format("{0}: DecimalPlaces {1} is outside [0, 15]", tag, field.DecimalPlaces));
            }

            if (!double.TryParse(field.Content, NumberStyles.Float, CultureInfo.InvariantCulture, out double content))
            {
                errors.Add(string.Format("{0}: Content '{1}' is not a valid number", tag, field.Content ?? string.Empty));
                return;
            }

            if (content < min || content > max)
            {
                errors.Add(string.Format("{0}: Content {1} is outside [{2}, {3}]",
                    tag, Format(content), Format(min), Format(max)));
            }
        }

        /// <summary>
        /// 格式化錯誤訊息裡的數值，固定文化以免小數點隨區域設定跡動。
        /// </summary>
        private static string Format(double value)
        {
            if (double.IsNegativeInfinity(value)) return "-Inf";
            if (double.IsPositiveInfinity(value)) return "Inf";
            return value.ToString("0.###############", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 解析布林字面值，接受 true/false/0/1/yes/no。
        /// </summary>
        /// <param name="text">待解析的文字。</param>
        /// <param name="value">解析結果。</param>
        /// <returns>可解析時為 <c>true</c>。</returns>
        public static bool TryParseBool(string text, out bool value)
        {
            value = false;
            if (string.IsNullOrEmpty(text)) return false;

            switch (text.Trim().ToLowerInvariant())
            {
                case "true":
                case "1":
                case "yes":
                    value = true;
                    return true;

                case "false":
                case "0":
                case "no":
                    value = false;
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// 要求是合法 C# 識別字，否則記一筆錯誤。
        /// </summary>
        private static void RequireIdentifier(string value, string label, IList<string> errors)
        {
            if (!NamingHelper.IsValidIdentifier(value))
            {
                errors.Add(string.Format("{0} '{1}' is not a valid identifier", label, value ?? string.Empty));
            }
        }

        /// <summary>
        /// 要求是合法的 namespace（一段以上的識別字，以 <c>.</c> 相接），否則記一筆錯誤。
        /// </summary>
        private static void RequireNamespace(string value, string label, IList<string> errors)
        {
            if (string.IsNullOrEmpty(value) || !value.Split('.').All(NamingHelper.IsValidIdentifier))
            {
                errors.Add(string.Format("{0} '{1}' is not a valid namespace", label, value ?? string.Empty));
            }
        }

        /// <summary>
        /// 要求在整份腳本內未曾出現過，否則記一筆重名錯誤。
        /// </summary>
        private static void RequireUnique(HashSet<string> seen, string value, string label, IList<string> errors)
        {
            if (string.IsNullOrEmpty(value)) return;

            if (!seen.Add(value))
            {
                errors.Add(string.Format("{0} '{1}' is duplicated", label, value));
            }
        }
    }
}