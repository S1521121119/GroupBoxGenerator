using IniUiGenerator.Core.Models;
using System;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace IniUiGenerator.Core.Scripting
{
    /// <summary>
    /// <see cref="GenerationScript"/> 的 XML 讀寫。只服務腳本，XmlSerializer 與讀寫設定集中在這裡一處。
    /// <para>
    /// 模型類別不加任何 Xml 屬性，採 XmlSerializer 預設對應：根元素為 <c>GenerationScript</c>，
    /// 每個屬性一個子元素，清單元素名即項目類別名（<c>ScriptField</c>、<c>ScriptEnumOption</c>）。
    /// </para>
    /// <para>
    /// 與 JSON 版的差異：值為 <c>null</c> 的字串與清單不寫出元素（載入時維持 <c>null</c>）；
    /// <c>double?</c> 的 <c>null</c> 寫成 <c>xsi:nil="true"</c>；空的 <c>Options</c> 載入後為 <c>null</c>。
    /// </para>
    /// </summary>
    public static class ScriptSerializer
    {
        /// <summary>腳本檔的建議副檔名。</summary>
        public const string FileExtension = ".gbscript.xml";

        /// <summary>檔案對話框用的篩選字串。</summary>
        public const string FileFilter = "Generation script (*.gbscript.xml)|*.gbscript.xml|XML (*.xml)|*.xml|All files (*.*)|*.*";

        /// <summary>
        /// 腳本的序列化器。只用 <see cref="Type"/> 建構的 XmlSerializer 由框架快取組件，這裡再快取實例省去查表。
        /// </summary>
        private static readonly XmlSerializer _serializer = new XmlSerializer(typeof(GenerationScript));

        /// <summary>
        /// 根元素的命名空間宣告。拿掉預設的 <c>xmlns:xsd</c>，只留 <c>xmlns:xsi</c> 給 <c>xsi:nil</c> 用，
        /// 免得每個 <c>null</c> 的 Min／Max 都各自宣告一次。
        /// </summary>
        private static readonly XmlSerializerNamespaces _namespaces = CreateNamespaces();

        /// <summary>
        /// 寫出設定。<c>NewLineHandling.Entitize</c> 把文字裡的 <c>\r</c> 寫成 <c>&amp;#xD;</c>，
        /// 讀回時才不會被 XML 換行正規化成 <c>\n</c>，多行說明可以原樣往返。
        /// </summary>
        private static readonly XmlWriterSettings _writerSettings = new XmlWriterSettings
        {
            Indent = true,
            IndentChars = "  ",
            NewLineChars = "\r\n",
            NewLineHandling = NewLineHandling.Entitize,
            Encoding = new UTF8Encoding(false)
        };

        /// <summary>
        /// 讀取設定。禁止 DTD 並關掉外部資源解析，手改或外來的檔案不能藉此讀取其他檔案。
        /// </summary>
        private static readonly XmlReaderSettings _readerSettings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        /// <summary>不含 BOM 的 UTF-8。</summary>
        private static readonly UTF8Encoding _utf8NoBom = new UTF8Encoding(false);

        /// <summary>
        /// 把腳本序列化成 XML 文字。宣告的 encoding 為 <c>utf-8</c>，與 <see cref="Save"/> 寫出的檔案一致。
        /// </summary>
        public static string ToXml(GenerationScript script)
        {
            using (var stringWriter = new Utf8StringWriter())
            {
                using (var xmlWriter = XmlWriter.Create(stringWriter, _writerSettings))
                {
                    _serializer.Serialize(xmlWriter, script, _namespaces);
                }
                return stringWriter.ToString();
            }
        }

        /// <summary>
        /// 從 XML 文字還原腳本。解析失敗時回傳 <c>null</c> 並帶出訊息，不讓例外逸出。
        /// </summary>
        /// <param name="xml">XML 文字。</param>
        /// <param name="error">失敗原因；成功時為 <c>null</c>。</param>
        /// <returns>還原出的腳本；失敗時為 <c>null</c>。</returns>
        public static GenerationScript FromXml(string xml, out string error)
        {
            error = null;

            if (string.IsNullOrEmpty(xml))
            {
                error = "script is empty";
                return null;
            }

            try
            {
                using (var stringReader = new StringReader(xml))
                using (var xmlReader = XmlReader.Create(stringReader, _readerSettings))
                {
                    if (!_serializer.CanDeserialize(xmlReader))
                    {
                        error = "root element is not <GenerationScript>";
                        return null;
                    }

                    var script = _serializer.Deserialize(xmlReader) as GenerationScript;
                    if (script == null)
                    {
                        error = "script deserialized to null";
                        return null;
                    }
                    RestoreNullOptions(script);
                    return script;
                }
            }
            catch (InvalidOperationException ex)
            {
                // XmlSerializer 把真正原因（格式錯誤、值轉換失敗）包在 InnerException，外層只有行列位置。
                error = ex.InnerException == null ? ex.Message : ex.Message + " " + ex.InnerException.Message;
                return null;
            }
            catch (XmlException ex)
            {
                // CanDeserialize 讀到根元素之前就遇到格式錯誤時，例外不會被 XmlSerializer 包起來。
                error = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// 以 UTF-8（不含 BOM）把腳本寫入檔案。
        /// </summary>
        public static void Save(GenerationScript script, string path)
        {
            File.WriteAllText(path, ToXml(script), _utf8NoBom);
        }

        /// <summary>
        /// 從檔案載入腳本。讀檔或解析失敗時回傳 <c>null</c> 並帶出訊息。
        /// </summary>
        /// <param name="path">腳本檔路徑。</param>
        /// <param name="error">失敗原因；成功時為 <c>null</c>。</param>
        /// <returns>載入的腳本；失敗時為 <c>null</c>。</returns>
        public static GenerationScript Load(string path, out string error)
        {
            try
            {
                return FromXml(File.ReadAllText(path), out error);
            }
            catch (IOException ex)
            {
                error = ex.Message;
                return null;
            }
            catch (UnauthorizedAccessException ex)
            {
                error = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// 把空的 <see cref="ScriptField.Options"/> 還原成 <c>null</c>。
        /// <para>
        /// XmlSerializer 讀取時，即使沒有 <c>Options</c> 元素也會建立空清單，
        /// 但模型約定非 Enum 時為 <c>null</c>。下游（驗證、產碼、預覽）都把空清單與 <c>null</c> 視為相同，
        /// 所以這裡一律還原成 <c>null</c>，存檔再讀回才與原腳本一致。
        /// </para>
        /// </summary>
        private static void RestoreNullOptions(GenerationScript script)
        {
            if (script.Fields == null)
            {
                return;
            }

            foreach (var field in script.Fields)
            {
                if (field != null && field.Options != null && field.Options.Count == 0)
                {
                    field.Options = null;
                }
            }
        }

        /// <summary>
        /// 建立根元素的命名空間宣告：不要預設命名空間與 <c>xsd</c>，只宣告 <c>xsi</c>。
        /// </summary>
        private static XmlSerializerNamespaces CreateNamespaces()
        {
            var namespaces = new XmlSerializerNamespaces();
            namespaces.Add("xsi", XmlSchema.InstanceNamespace);
            return namespaces;
        }

        /// <summary>
        /// 回報 UTF-8 的 <see cref="StringWriter"/>。StringWriter 預設回報 UTF-16，
        /// XmlWriter 會照它寫出 <c>encoding="utf-16"</c>，與實際存檔的 UTF-8 不符。
        /// </summary>
        private sealed class Utf8StringWriter : StringWriter
        {
            /// <summary>不含 BOM 的 UTF-8。</summary>
            public override Encoding Encoding
            {
                get { return _utf8NoBom; }
            }
        }
    }
}