using IniUiGenerator.Core.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace IniUiGenerator.Core.Output
{
    /// <summary>
    /// 把 GroupBox 放上剪貼簿，讓 Visual Studio 的 WinForms 設計工具能直接貼上。
    /// <para>
    /// 用的是設計工具自己的剪貼簿格式 <c>CF_DESIGNERCOMPONENTS_V2</c>，內容為
    /// <see cref="ComponentSerializationService"/> 產出的序列化資料。
    /// </para>
    /// <para>
    /// <b>為什麼要開一個 <see cref="DesignSurface"/></b>：這組序列化 API 表面上可以直接
    /// <c>new CodeDomComponentSerializationService()</c> 拿來用，實際上不行——沒有設計工具主機時，
    /// 屬性完全不會被序列化（只留下「建一個 GroupBox」這種空殼，座標、尺寸、文字全丟）。
    /// 屬性是靠主機的設計工具與變更通知累積下來的，所以這裡必須真的開一個離線的設計工具主機，
    /// 用 <c>IDesignerHost.CreateComponent</c> 建元件、透過 <see cref="TypeDescriptor"/> 設屬性。
    /// </para>
    /// <para>
    /// 本類別<b>只讀腳本</b>：不得引用 ConfigSection，也不得呼叫 NamingHelper 或 LayoutMetrics。
    /// </para>
    /// </summary>
    public static class ClipboardExporter
    {
        /// <summary>Visual Studio 設計工具用來搬移元件的剪貼簿格式名稱。</summary>
        public const string DesignerComponentsFormat = "CF_DESIGNERCOMPONENTS_V2";

        /// <summary>一次複製多個 GroupBox 時的垂直間距。</summary>
        private const int _groupBoxSpacing = 6;

        /// <summary>
        /// 會被複製到設計工具元件上的屬性，順序有意義。
        /// <para>
        /// <c>AutoSize</c> 必須早於 <c>Size</c>（不然尺寸會被自動縮放蓋掉），
        /// <c>Minimum</c>/<c>Maximum</c> 必須早於 <c>Value</c>（不然初始值會被夾掉），
        /// <c>Anchor</c> 必須晚於 <c>Location</c>/<c>Size</c>（不然錨點距離會照舊邊界算）。
        /// 用白名單而不是「全部 ShouldSerialize 的屬性」：後者會連 <c>Font</c>
        /// 這類不該跟著跑的東西一起搬走。
        /// </para>
        /// </summary>
        private static readonly string[] _copiedProperties =
        {
            "AutoSize",
            "Text",
            "TextAlign",
            "Padding",
            "DropDownStyle",
            "FormattingEnabled",
            "Checked",
            "CheckState",
            "DecimalPlaces",
            "Increment",
            "Minimum",
            "Maximum",
            "Value",
            "Location",
            "Size",
            // Anchor 必須排在 Location/Size 之後，先有邊界才算得出錨點距離。
            "Anchor",
            // 設計工具會遮蔽（shadow）這兩個屬性：畫面上照樣顯示、可點，但序列化時寫出設定的值。
            "Enabled",
            "Visible"
        };

        /// <summary>
        /// 依腳本建出控制項樹，序列化成設計工具認得的位元組。
        /// </summary>
        /// <param name="script">來源腳本。</param>
        /// <returns>序列化後的位元組。</returns>
        public static byte[] Serialize(GenerationScript script)
        {
            if (script == null) throw new ArgumentNullException("script");

            return Serialize(new[] { script });
        }

        /// <summary>
        /// 依多份腳本建出控制項樹，一起序列化；各 GroupBox 依清單順序由上往下排。
        /// </summary>
        /// <param name="scripts">來源腳本。</param>
        /// <returns>序列化後的位元組。</returns>
        public static byte[] Serialize(IList<GenerationScript> scripts)
        {
            if (scripts == null) throw new ArgumentNullException("scripts");

            using (var surface = new DesignSurface())
            {
                surface.BeginLoad(typeof(UserControl));

                var host = (IDesignerHost)surface.GetService(typeof(IDesignerHost));
                var root = (Control)host.RootComponent;
                var groupBoxes = new List<GroupBox>();
                var top = 0;
                foreach (var script in scripts)
                {
                    var groupBox = Rebuild(script, host, root);
                    TypeDescriptor.GetProperties(groupBox)["Location"].SetValue(groupBox, new Point(0, top));
                    top = groupBox.Bottom + _groupBoxSpacing;
                    groupBoxes.Add(groupBox);
                }

                // DesignSurface 只在走 CodeDom 載入器時才會登記 ComponentSerializationService，
                // 這裡是型別載入（BeginLoad(typeof(UserControl))），所以自己建一個並把 surface 當 provider。
                var service = new CodeDomComponentSerializationService(surface);
                using (var store = service.CreateStore())
                {
                    foreach (var groupBox in groupBoxes)
                    {
                        service.Serialize(store, groupBox);
                        foreach (Control child in groupBox.Controls) service.Serialize(store, child);
                    }

                    store.Close();

                    using (var stream = new MemoryStream())
                    {
                        store.Save(stream);
                        return stream.ToArray();
                    }
                }
            }
        }

        /// <summary>
        /// 把序列化的位元組還原並描述其內容，供自動測試檢查來回一致。
        /// <para>
        /// 回傳字串而不是元件本身：還原出來的元件屬於臨時的 <see cref="DesignSurface"/>，
        /// 一離開這個方法就會連同主機一起被 Dispose，交出去只會拿到空殼。
        /// </para>
        /// </summary>
        /// <param name="data"><see cref="Serialize(GenerationScript)"/> 的輸出。</param>
        /// <returns>
        /// 每個控制項一行，格式為
        /// <c>名稱|型別|X,Y|寬x高|文字|子控制項數|附加資訊</c>。
        /// </returns>
        public static IList<string> Describe(byte[] data)
        {
            var lines = new List<string>();

            using (var surface = new DesignSurface())
            {
                surface.BeginLoad(typeof(UserControl));

                var host = (IDesignerHost)surface.GetService(typeof(IDesignerHost));
                var service = new CodeDomComponentSerializationService(surface);

                using (var stream = new MemoryStream(data))
                {
                    var store = service.LoadStore(stream);
                    foreach (var item in service.Deserialize(store, host.Container))
                    {
                        if (!(item is Control control)) continue;
                        lines.Add(Describe(control));
                    }
                }
            }

            return lines;
        }

        /// <summary>
        /// 描述單一控制項。名稱取自 <c>Site</c>——那才是設計工具認的名字。
        /// </summary>
        private static string Describe(Control control)
        {
            var name = control.Site == null ? string.Empty : control.Site.Name;
            return string.Join("|",
                name,
                control.GetType().Name,
                control.Location.X + "," + control.Location.Y,
                control.Width + "x" + control.Height,
                control.Text,
                control.Controls.Count.ToString(),
                Extra(control));
        }

        /// <summary>
        /// 取型別專屬的附加資訊，讓測試看得到候選項目與數值設定有沒有跟著過來。
        /// </summary>
        private static string Extra(Control control)
        {
            if (control is ComboBox comboBox)
            {
                var items = new string[comboBox.Items.Count];
                comboBox.Items.CopyTo(items, 0);
                return string.Join(",", items);
            }

            if (control is NumericUpDown numericUpDown)
            {
                return string.Format("places={0};value={1};min={2};max={3}",
                    numericUpDown.DecimalPlaces, numericUpDown.Value,
                    numericUpDown.Minimum, numericUpDown.Maximum);
            }

            if (control is CheckBox checkBox) return "checked=" + checkBox.Checked;

            if (control is Label label) return "autosize=" + label.AutoSize + ";align=" + label.TextAlign;

            return string.Empty;
        }

        /// <summary>
        /// 依腳本建出控制項樹並放上剪貼簿。
        /// </summary>
        /// <param name="script">來源腳本。</param>
        /// <param name="error">失敗原因；成功時為 <c>null</c>。</param>
        /// <returns>成功時為 <c>true</c>。</returns>
        public static bool CopyToClipboard(GenerationScript script, out string error)
        {
            if (script == null) throw new ArgumentNullException("script");

            return CopyToClipboard(new[] { script }, out error);
        }

        /// <summary>
        /// 依多份腳本建出控制項樹並一起放上剪貼簿。
        /// </summary>
        /// <param name="scripts">來源腳本。</param>
        /// <param name="error">失敗原因；成功時為 <c>null</c>。</param>
        /// <returns>成功時為 <c>true</c>。</returns>
        public static bool CopyToClipboard(IList<GenerationScript> scripts, out string error)
        {
            error = null;

            try
            {
                var data = new DataObject();
                data.SetData(DesignerComponentsFormat, Serialize(scripts));
                Clipboard.SetDataObject(data, true);
                return true;
            }
            catch (System.Runtime.InteropServices.ExternalException ex)
            {
                // 剪貼簿被別的行程鎖住時會走到這裡，不該讓整個程式掛掉。
                error = ex.Message;
                return false;
            }
            catch (InvalidOperationException ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 在設計工具主機裡重建腳本描述的 GroupBox。
        /// <para>
        /// 先用 <see cref="CustomGroupBoxRenderer"/> 畫一份離線的樹當範本，再把屬性抄到主機建的元件上。
        /// 這樣 Preview 與 Copy 出來的東西保證一致，不必維護第二套建構邏輯。
        /// </para>
        /// </summary>
        private static GroupBox Rebuild(GenerationScript script, IDesignerHost host, Control root)
        {
            using (var template = CustomGroupBoxRenderer.Build(script, null))
            {
                var groupBox = (GroupBox)host.CreateComponent(typeof(GroupBox), UniqueName(host, template.Name));
                root.Controls.Add(groupBox);
                CopyProperties(template, groupBox);

                foreach (Control child in template.Controls)
                {
                    var target = (Control)host.CreateComponent(child.GetType(), UniqueName(host, child.Name));
                    groupBox.Controls.Add(target);
                    CopyItems(child, target, host);
                    CopyProperties(child, target);
                }

                return groupBox;
            }
        }

        /// <summary>
        /// 不同 Section 有同名欄位時控制項名稱會重複，而主機不接受重名，後者加上流水號。
        /// </summary>
        private static string UniqueName(IDesignerHost host, string name)
        {
            var result = name;
            for (var i = 2; host.Container.Components[result] != null; i++) result = name + i;
            return result;
        }

        /// <summary>
        /// 依白名單把屬性抄過去。抄之前先問 <see cref="TypeDescriptor"/>，目標沒有該屬性就跳過。
        /// </summary>
        private static void CopyProperties(Control source, Control target)
        {
            var properties = TypeDescriptor.GetProperties(target);

            foreach (var name in _copiedProperties)
            {
                var property = properties[name];
                if (property == null || property.IsReadOnly) continue;

                var value = TypeDescriptor.GetProperties(source)[name];
                if (value == null) continue;

                property.SetValue(target, value.GetValue(source));
            }
        }

        /// <summary>
        /// 抄 ComboBox 的候選項目。
        /// <para>
        /// <c>Items</c> 是唯讀的集合屬性，只能直接往裡面加；加完要自己發變更通知，
        /// 否則設計工具不知道它變了，序列化時就不會寫出來。
        /// </para>
        /// </summary>
        private static void CopyItems(Control source, Control target, IDesignerHost host)
        {
            if (!(source is ComboBox sourceBox) || !(target is ComboBox targetBox) || sourceBox.Items.Count == 0) return;

            var changeService = (IComponentChangeService)host.GetService(typeof(IComponentChangeService));
            var property = TypeDescriptor.GetProperties(targetBox)["Items"];

            changeService?.OnComponentChanging(targetBox, property);

            var items = new object[sourceBox.Items.Count];
            sourceBox.Items.CopyTo(items, 0);
            targetBox.Items.AddRange(items);

            changeService?.OnComponentChanged(targetBox, property, null, null);
        }

        /// <summary>
        /// 列出腳本會產生的控制項名稱（GroupBox 加上每一列的 Label 與輸入控制項），供測試比對。
        /// </summary>
        public static IList<string> NamesOf(GenerationScript script)
        {
            var names = new List<string> { script.Layout.GroupBoxName };
            foreach (var field in script.Fields)
            {
                names.Add(field.LabelName);
                names.Add(field.ControlName);
            }
            return names;
        }
    }
}