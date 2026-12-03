using GroupBoxGenerator.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Text;

namespace GroupBoxGenerator.Scripting
{
    /// <summary>
    /// <see cref="GenerationScript"/> 的 JSON 讀寫。Newtonsoft 的設定集中在這裡一處。
    /// </summary>
    public static class ScriptSerializer
    {
        /// <summary>腳本檔的建議副檔名。</summary>
        public const string FileExtension = ".gbscript.json";

        /// <summary>檔案對話框用的篩選字串。</summary>
        public const string FileFilter = "Generation script (*.gbscript.json)|*.gbscript.json|JSON (*.json)|*.json|All files (*.*)|*.*";

        /// <summary>
        /// 序列化設定。<c>NullValueHandling.Include</c> 是刻意的：
        /// 不適用的欄位也要寫出 <c>null</c>，手改的人才看得出有哪些格子可填。
        /// </summary>
        private static readonly JsonSerializerSettings _settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Include,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        /// <summary>不含 BOM 的 UTF-8。</summary>
        private static readonly UTF8Encoding _utf8NoBom = new UTF8Encoding(false);

        /// <summary>
        /// 把腳本序列化成 JSON 文字。
        /// </summary>
        public static string ToJson(GenerationScript script)
        {
            return JsonConvert.SerializeObject(script, _settings);
        }

        /// <summary>
        /// 從 JSON 文字還原腳本。解析失敗時回傳 <c>null</c> 並帶出訊息，不讓例外逸出。
        /// </summary>
        /// <param name="json">JSON 文字。</param>
        /// <param name="error">失敗原因；成功時為 <c>null</c>。</param>
        /// <returns>還原出的腳本；失敗時為 <c>null</c>。</returns>
        public static GenerationScript FromJson(string json, out string error)
        {
            error = null;

            if (string.IsNullOrEmpty(json))
            {
                error = "script is empty";
                return null;
            }

            try
            {
                var script = JsonConvert.DeserializeObject<GenerationScript>(json, _settings);
                if (script == null)
                {
                    error = "script deserialized to null";
                    return null;
                }
                return script;
            }
            catch (JsonException ex)
            {
                error = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// 以 UTF-8（不含 BOM）把腳本寫入檔案。
        /// </summary>
        public static void Save(GenerationScript script, string path)
        {
            File.WriteAllText(path, ToJson(script), _utf8NoBom);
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
                return FromJson(File.ReadAllText(path), out error);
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
    }
}