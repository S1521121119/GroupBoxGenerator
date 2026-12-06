using IniUiGenerator.Core.Models;
using IniUiGenerator.Core.Scripting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace IniUiGenerator.Core.Output
{
    /// <summary>
    /// 負責將 <see cref="GenerationScript"/> 對應的 C#（與選用腳本 XML）檔案寫入磁碟。
    /// UI 與 CLI 共用同一套檔名、目錄與編碼規則。
    /// </summary>
    public static class CodeFileExporter
    {
        private static readonly UTF8Encoding Utf8WithBom = new UTF8Encoding(true);
        private static readonly UTF8Encoding Utf8WithoutBom = new UTF8Encoding(false);

        /// <summary>
        /// 計算實際寫入檔案的目標資料夾。
        /// </summary>
        public static string GetSectionDirectory(string parentDirectory, GenerationScript script, bool createSectionFolder = true)
        {
            if (string.IsNullOrWhiteSpace(parentDirectory))
                throw new ArgumentException("Parent directory is required.", nameof(parentDirectory));
            if (script == null)
                throw new ArgumentNullException(nameof(script));

            return createSectionFolder
                ? Path.Combine(parentDirectory, script.BaseName)
                : parentDirectory;
        }

        /// <summary>
        /// 列出匯出此腳本會產生的檔名清單。
        /// </summary>
        public static IReadOnlyList<string> GetFileNames(GenerationScript script, bool includeScriptXml = false)
        {
            if (script == null) throw new ArgumentNullException(nameof(script));

            var names = new List<string>(5)
            {
                CodeGenerator.ControlFileName(script),
                CodeGenerator.DesignerFileName(script),
                CodeGenerator.SettingFileName(script),
                CodeGenerator.BinderFileName(script)
            };

            if (includeScriptXml)
            {
                names.Add(script.BaseName + ScriptSerializer.FileExtension);
            }

            return names;
        }

        /// <summary>
        /// 產生此腳本對應的所有檔案內容（鍵為檔名，值為文字內容）。
        /// </summary>
        public static IDictionary<string, string> BuildFileContents(GenerationScript script, bool includeScriptXml = false)
        {
            if (script == null) throw new ArgumentNullException(nameof(script));

            var files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { CodeGenerator.ControlFileName(script), CodeGenerator.GenerateControl(script) },
                { CodeGenerator.DesignerFileName(script), CodeGenerator.GenerateDesigner(script) },
                { CodeGenerator.SettingFileName(script), CodeGenerator.GenerateSetting(script) },
                { CodeGenerator.BinderFileName(script), CodeGenerator.GenerateBinder(script) }
            };

            if (includeScriptXml)
            {
                files[script.BaseName + ScriptSerializer.FileExtension] = ScriptSerializer.ToXml(script);
            }

            return files;
        }

        /// <summary>
        /// 取得目標資料夾中已存在、將會衝突的檔案完整路徑。
        /// </summary>
        public static IReadOnlyList<string> GetExistingFiles(
            GenerationScript script,
            string parentDirectory,
            bool createSectionFolder = true,
            bool includeScriptXml = false)
        {
            var directory = GetSectionDirectory(parentDirectory, script, createSectionFolder);
            return GetFileNames(script, includeScriptXml)
                .Select(name => Path.Combine(directory, name))
                .Where(File.Exists)
                .ToList();
        }

        /// <summary>
        /// 計算輸出後的完整檔案路徑（不寫檔）。
        /// </summary>
        public static IReadOnlyList<string> GetTargetPaths(
            GenerationScript script,
            string parentDirectory,
            bool createSectionFolder = true,
            bool includeScriptXml = false)
        {
            var directory = GetSectionDirectory(parentDirectory, script, createSectionFolder);
            return GetFileNames(script, includeScriptXml)
                .Select(name => Path.Combine(directory, name))
                .ToList();
        }

        /// <summary>
        /// 將腳本產出的所有檔案寫入磁碟。
        /// </summary>
        /// <returns>實際寫入的檔案完整路徑清單。</returns>
        public static IReadOnlyList<string> Export(
            GenerationScript script,
            string parentDirectory,
            bool createSectionFolder = true,
            bool overwrite = true,
            bool includeScriptXml = false)
        {
            if (script == null) throw new ArgumentNullException(nameof(script));

            var directory = GetSectionDirectory(parentDirectory, script, createSectionFolder);
            var files = BuildFileContents(script, includeScriptXml);

            if (!overwrite)
            {
                var existing = files.Keys
                    .Select(name => Path.Combine(directory, name))
                    .Where(File.Exists)
                    .ToList();
                if (existing.Count > 0)
                {
                    throw new IOException("Target file(s) already exist: " + string.Join(", ", existing));
                }
            }

            Directory.CreateDirectory(directory);

            var written = new List<string>(files.Count);
            foreach (var pair in files)
            {
                var path = Path.Combine(directory, pair.Key);
                var isXml = pair.Key.EndsWith(ScriptSerializer.FileExtension, StringComparison.OrdinalIgnoreCase);
                File.WriteAllText(path, pair.Value, isXml ? Utf8WithoutBom : Utf8WithBom);
                written.Add(path);
            }

            return written;
        }
    }
}
