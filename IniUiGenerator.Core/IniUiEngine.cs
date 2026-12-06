using IniUiGenerator.Core.IniConfig;
using IniUiGenerator.Core.Models;
using IniUiGenerator.Core.Output;
using IniUiGenerator.Core.Scripting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace IniUiGenerator.Core
{
    /// <summary>
    /// 批次從 INI 產生 WinForms 程式碼與 GroupBox 的選項。
    /// </summary>
    public sealed class GenerationOptions
    {
        /// <summary>產出程式碼的 namespace；為空白時依來源檔名推導，無檔名時用預設值。</summary>
        public string Namespace { get; set; }

        /// <summary>只產生指定的 Section 名稱（不分大小寫）；為 <c>null</c> 或空集合時產生全部。</summary>
        public IList<string> Sections { get; set; }

        /// <summary>量測排版並寫入產出 Designer 的字型；<c>null</c> 時以 <see cref="Control.DefaultFont"/> 量測，且不輸出 Font。</summary>
        public Font Font { get; set; }

        /// <summary>是否在輸出目錄下建立一層以 Namespace 命名的資料夾。預設 <c>true</c>。</summary>
        public bool CreateNamespaceFolder { get; set; } = true;

        /// <summary>是否為每個 Section 建立一層以 BaseName 命名的資料夾。預設 <c>true</c>。</summary>
        public bool CreateSectionFolder { get; set; } = true;

        /// <summary>目標檔案已存在時是否覆寫。預設 <c>true</c>。</summary>
        public bool Overwrite { get; set; } = true;

        /// <summary>是否一併輸出 <c>.gbscript.xml</c> 腳本檔。預設 <c>false</c>。</summary>
        public bool EmitScriptXml { get; set; }

        /// <summary>僅解析、建置與驗證，不建立資料夾也不寫入任何檔案。預設 <c>false</c>。</summary>
        public bool DryRun { get; set; }

        /// <summary>遇到驗證失敗的 Section 時略過並繼續輸出其他合法 Section。預設 <c>false</c>。</summary>
        public bool ContinueOnError { get; set; }
    }

    /// <summary>
    /// 單一 Section 的產生結果。
    /// </summary>
    public sealed class SectionGenerationResult
    {
        public SectionGenerationResult(
            string sectionName,
            string baseName,
            GenerationScript script,
            IReadOnlyList<string> errors,
            IReadOnlyList<string> writtenFiles)
        {
            SectionName = sectionName;
            BaseName = baseName;
            Script = script;
            Errors = errors ?? Array.Empty<string>();
            WrittenFiles = writtenFiles ?? Array.Empty<string>();
        }

        public string SectionName { get; }
        public string BaseName { get; }
        public GenerationScript Script { get; }
        public IReadOnlyList<string> Errors { get; }
        public IReadOnlyList<string> WrittenFiles { get; }
        public bool Succeeded => Errors.Count == 0 && Script != null && WrittenFiles.Count > 0;
    }

    /// <summary>
    /// 整份 INI 批次產生的彙總結果。
    /// </summary>
    public sealed class BatchGenerationResult
    {
        public BatchGenerationResult(
            string ns,
            string outputDirectory,
            IReadOnlyList<string> parseWarnings,
            IReadOnlyList<string> errors,
            IReadOnlyList<SectionGenerationResult> sections)
        {
            Namespace = ns;
            OutputDirectory = outputDirectory;
            ParseWarnings = parseWarnings ?? Array.Empty<string>();
            Errors = errors ?? Array.Empty<string>();
            Sections = sections ?? Array.Empty<SectionGenerationResult>();
        }

        public string Namespace { get; }
        public string OutputDirectory { get; }
        public IReadOnlyList<string> ParseWarnings { get; }
        public IReadOnlyList<string> Errors { get; }
        public IReadOnlyList<SectionGenerationResult> Sections { get; }

        public bool Succeeded =>
            Errors.Count == 0 &&
            Sections.Count > 0 &&
            Sections.All(section => section.Succeeded);
    }

    /// <summary>
    /// 重新整理 INI 結構的選項。
    /// </summary>
    public sealed class ReformatOptions
    {
        /// <summary>輸出檔已存在時是否覆寫。預設 <c>true</c>。</summary>
        public bool Overwrite { get; set; } = true;

        /// <summary>僅解析與驗證，不寫入檔案。預設 <c>false</c>。</summary>
        public bool DryRun { get; set; }
    }

    /// <summary>
    /// 重新整理 INI 結構的結果。
    /// </summary>
    public sealed class ReformatResult
    {
        public ReformatResult(string outputPath, IReadOnlyList<string> warnings, IReadOnlyList<string> errors, bool written)
        {
            OutputPath = outputPath;
            Warnings = warnings ?? Array.Empty<string>();
            Errors = errors ?? Array.Empty<string>();
            Written = written;
        }

        public string OutputPath { get; }
        public IReadOnlyList<string> Warnings { get; }
        public IReadOnlyList<string> Errors { get; }
        public bool Written { get; }
        public bool Succeeded => Errors.Count == 0;
    }

    /// <summary>
    /// 核心入口：整合 INI 解析、腳本建置／驗證、GroupBox 渲染與批次產碼。
    /// </summary>
    public static class IniUiEngine
    {
        /// <summary>未指定且無法從檔名推導時使用的預設 Namespace。</summary>
        public const string DefaultNamespace = "CustomSetting";

        /// <summary>
        /// 建立工具預設的 INI 解析選項：缺 Name 時由 key 拆詞，缺預設值標記時沿用目前值。
        /// </summary>
        public static ConfigParseOptions CreateDefaultParseOptions()
        {
            return new ConfigParseOptions
            {
                DefaultName = NamingHelper.ToDisplayText,
                UseValueAsDefault = true
            };
        }

        /// <summary>
        /// 決定最終使用的 Namespace。
        /// </summary>
        public static string ResolveNamespace(string explicitNamespace, string iniFilePath = null)
        {
            if (!string.IsNullOrWhiteSpace(explicitNamespace))
                return explicitNamespace.Trim();

            if (!string.IsNullOrWhiteSpace(iniFilePath))
            {
                try
                {
                    return NamingHelper.ToSafeIdentifier(Path.GetFileNameWithoutExtension(iniFilePath));
                }
                catch (ArgumentException)
                {
                    return DefaultNamespace;
                }
            }

            return DefaultNamespace;
        }

        private static bool IsValidNamespace(string ns)
        {
            return !string.IsNullOrEmpty(ns) && ns.Split('.').All(NamingHelper.IsValidIdentifier);
        }

        /// <summary>
        /// 解析 INI 文字為 <see cref="ConfigDocument"/>。
        /// </summary>
        public static ConfigDocument ParseText(string iniText, out IList<string> warnings, ConfigParseOptions options = null)
        {
            return ConfigDocument.Parse(iniText, out warnings, options ?? CreateDefaultParseOptions());
        }

        /// <summary>
        /// 讀取並解析 INI 檔案為 <see cref="ConfigDocument"/>。
        /// </summary>
        public static ConfigDocument ParseFile(string iniFilePath, out IList<string> warnings, ConfigParseOptions options = null)
        {
            return ConfigDocument.Load(iniFilePath, out warnings, options ?? CreateDefaultParseOptions());
        }

        /// <summary>
        /// 由單一 <see cref="ConfigSection"/> 建置 <see cref="GenerationScript"/>。
        /// </summary>
        public static GenerationScript BuildScript(
            ConfigSection section,
            string ns = DefaultNamespace,
            string baseName = null,
            Font font = null,
            bool embedFont = false)
        {
            if (section == null) throw new ArgumentNullException(nameof(section));

            var resolvedBaseName = string.IsNullOrWhiteSpace(baseName)
                ? NamingHelper.ToSafeIdentifier(section.Name)
                : baseName.Trim();
            var resolvedFont = font ?? Control.DefaultFont;

            return ScriptBuilder.Build(section, ns, resolvedBaseName, resolvedFont, embedFont && font != null);
        }

        /// <summary>
        /// 建置並驗證單一 Section 的 <see cref="GenerationScript"/>。
        /// </summary>
        public static bool TryBuildValidatedScript(
            ConfigSection section,
            string ns,
            out GenerationScript script,
            out IList<string> errors,
            string baseName = null,
            Font font = null)
        {
            var built = BuildScript(section, ns, baseName, font);
            if (ScriptValidator.Validate(built, out errors))
            {
                script = built;
                return true;
            }

            script = null;
            return false;
        }

        /// <summary>
        /// 由已驗證的 <see cref="GenerationScript"/> 建立可互動的 WinForms <see cref="GroupBox"/>。
        /// </summary>
        public static GroupBox RenderGroupBox(GenerationScript script, ToolTip toolTip = null)
        {
            if (script == null) throw new ArgumentNullException(nameof(script));
            return CustomGroupBoxRenderer.Build(script, toolTip);
        }

        /// <summary>
        /// 從 INI 檔案直接解析、驗證並輸出各 Section 的程式碼檔案到 <paramref name="targetFolder"/>。
        /// </summary>
        public static BatchGenerationResult GenerateFromFile(
            string iniFilePath,
            string targetFolder,
            GenerationOptions options = null)
        {
            options = options ?? new GenerationOptions();
            var ns = ResolveNamespace(options.Namespace, iniFilePath);
            if (!IsValidNamespace(ns))
            {
                return Fail(ns, string.Empty, string.Format("Namespace '{0}' is not a valid namespace.", ns));
            }

            if (!TryResolveOutputDirectory(targetFolder, ns, options.CreateNamespaceFolder, out string outputDir, out string outputDirError))
            {
                return Fail(ns, string.Empty, outputDirError);
            }

            if (string.IsNullOrWhiteSpace(iniFilePath))
            {
                return Fail(ns, outputDir, "Input INI file path is required.");
            }

            string fullIniPath;
            try
            {
                fullIniPath = Path.GetFullPath(iniFilePath);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            {
                return Fail(ns, outputDir, "Invalid input INI file path: " + ex.Message);
            }

            if (!File.Exists(fullIniPath))
            {
                return Fail(ns, outputDir, "Input INI file not found: " + iniFilePath);
            }

            ConfigDocument document;
            IList<string> warnings;
            try
            {
                document = ParseFile(fullIniPath, out warnings);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return Fail(ns, outputDir, "Failed to read INI file: " + ex.Message);
            }

            return GenerateFromDocument(document, targetFolder, options, warnings, fullIniPath);
        }

        /// <summary>
        /// 從已解析的 <see cref="ConfigDocument"/> 驗證並輸出各 Section 的程式碼檔案到 <paramref name="targetFolder"/>。
        /// </summary>
        public static BatchGenerationResult GenerateFromDocument(
            ConfigDocument document,
            string targetFolder,
            GenerationOptions options = null,
            IList<string> parseWarnings = null,
            string sourceFilePath = null)
        {
            options = options ?? new GenerationOptions();
            var warnings = parseWarnings != null
                ? (IReadOnlyList<string>)new List<string>(parseWarnings)
                : Array.Empty<string>();
            var ns = ResolveNamespace(options.Namespace, sourceFilePath);

            if (!IsValidNamespace(ns))
                return Fail(ns, string.Empty, string.Format("Namespace '{0}' is not a valid namespace.", ns), warnings);

            if (!TryResolveOutputDirectory(targetFolder, ns, options.CreateNamespaceFolder, out string outputDir, out string outputDirError))
                return Fail(ns, string.Empty, outputDirError, warnings);

            if (document == null)
                return Fail(ns, outputDir, "Config document is null.", warnings);

            if (document.Sections.Count == 0)
                return Fail(ns, outputDir, "No sections found in INI document.", warnings);

            var errors = new List<string>();
            var selectedSections = SelectSections(document, options.Sections, errors);
            if (errors.Count > 0)
            {
                return new BatchGenerationResult(ns, outputDir, warnings, errors, Array.Empty<SectionGenerationResult>());
            }

            if (selectedSections.Count == 0)
            {
                return Fail(ns, outputDir, "No matching sections selected.", warnings);
            }

            var builtEntries = new List<(ConfigSection Section, string BaseName, GenerationScript Script, IReadOnlyList<string> Errors)>();
            foreach (var section in selectedSections)
            {
                var baseName = NamingHelper.ToSafeIdentifier(section.Name);
                var script = BuildScript(section, ns, baseName, options.Font, options.Font != null);
                var valid = ScriptValidator.Validate(script, out IList<string> validationErrors);
                builtEntries.Add((
                    section,
                    baseName,
                    valid ? script : null,
                    valid ? (IReadOnlyList<string>)Array.Empty<string>() : new List<string>(validationErrors)));
            }

            var validEntries = builtEntries.Where(x => x.Script != null).ToList();
            var duplicates = validEntries
                .GroupBy(x => x.Script.BaseName, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicates.Count > 0)
            {
                errors.Add("Duplicate BaseName detected: " + string.Join(", ", duplicates));
            }

            var fileCollisions = validEntries
                .SelectMany(x => CodeFileExporter.GetTargetPaths(
                    x.Script,
                    outputDir,
                    options.CreateSectionFolder,
                    options.EmitScriptXml))
                .GroupBy(path => path, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => Path.GetFileName(g.Key))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (fileCollisions.Count > 0)
            {
                errors.Add("Target file name collision across sections: " + string.Join(", ", fileCollisions));
            }

            var hasValidationFailure = builtEntries.Any(x => x.Script == null);
            var canWrite = errors.Count == 0 && (!hasValidationFailure || options.ContinueOnError);

            if (canWrite && !options.Overwrite)
            {
                var conflicts = new List<string>();
                foreach (var entry in validEntries)
                {
                    conflicts.AddRange(CodeFileExporter.GetExistingFiles(
                        entry.Script,
                        outputDir,
                        options.CreateSectionFolder,
                        options.EmitScriptXml));
                }

                if (conflicts.Count > 0)
                {
                    errors.Add("Target file(s) already exist (overwrite disabled): " + string.Join(", ", conflicts));
                    canWrite = false;
                }
            }

            var results = new List<SectionGenerationResult>(builtEntries.Count);
            foreach (var entry in builtEntries)
            {
                if (entry.Script == null)
                {
                    results.Add(new SectionGenerationResult(entry.Section.Name, entry.BaseName, null, entry.Errors, Array.Empty<string>()));
                    continue;
                }

                if (!canWrite)
                {
                    results.Add(new SectionGenerationResult(entry.Section.Name, entry.BaseName, entry.Script, entry.Errors, Array.Empty<string>()));
                    continue;
                }

                if (options.DryRun)
                {
                    var planned = CodeFileExporter.GetTargetPaths(
                        entry.Script,
                        outputDir,
                        options.CreateSectionFolder,
                        options.EmitScriptXml);
                    results.Add(new SectionGenerationResult(entry.Section.Name, entry.BaseName, entry.Script, Array.Empty<string>(), planned));
                    continue;
                }

                try
                {
                    var written = CodeFileExporter.Export(
                        entry.Script,
                        outputDir,
                        options.CreateSectionFolder,
                        options.Overwrite,
                        options.EmitScriptXml);
                    results.Add(new SectionGenerationResult(entry.Section.Name, entry.BaseName, entry.Script, Array.Empty<string>(), written));
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    results.Add(new SectionGenerationResult(
                        entry.Section.Name,
                        entry.BaseName,
                        entry.Script,
                        new[] { "Export failed: " + ex.Message },
                        Array.Empty<string>()));
                }
            }

            return new BatchGenerationResult(ns, outputDir, warnings, errors, results);
        }

        /// <summary>
        /// 讀取 INI，把註解整理成結構化格式後寫到 <paramref name="outputPath"/>。
        /// 輸入不是合法 UTF-8（無 BOM）、或解析時有內容會被丟掉時拒絕寫檔，避免毀損資料。
        /// </summary>
        public static ReformatResult ReformatFile(string inputPath, string outputPath, ReformatOptions options = null)
        {
            options = options ?? new ReformatOptions();

            string fullInput, fullOutput;
            try
            {
                fullInput = Path.GetFullPath(inputPath);
                fullOutput = Path.GetFullPath(outputPath);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            {
                return ReformatFail(outputPath, "Invalid path: " + ex.Message);
            }

            if (!File.Exists(fullInput))
                return ReformatFail(fullOutput, "Input INI file not found: " + inputPath);

            string text;
            try
            {
                var bytes = File.ReadAllBytes(fullInput);
                text = DecodeStrict(bytes);
            }
            catch (DecoderFallbackException)
            {
                return ReformatFail(fullOutput, "Input INI is not UTF-8 (no BOM, invalid bytes); convert it to UTF-8 first.");
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return ReformatFail(fullOutput, "Failed to read INI file: " + ex.Message);
            }

            var document = ParseText(text, out IList<string> warnings);
            var warningList = new List<string>(warnings);

            if (document.HasDroppedContent)
            {
                return new ReformatResult(fullOutput, warningList,
                    new[] { "Input has content that cannot be preserved (keys outside sections, invalid lines or duplicate keys); fix it first." },
                    false);
            }

            if (document.Sections.Count == 0)
                return new ReformatResult(fullOutput, warningList, new[] { "No sections found in INI document." }, false);

            var samePath = string.Equals(fullInput, fullOutput, StringComparison.OrdinalIgnoreCase);
            if (!options.Overwrite && !samePath && File.Exists(fullOutput))
                return new ReformatResult(fullOutput, warningList, new[] { "Target file already exists (overwrite disabled): " + fullOutput }, false);

            if (options.DryRun)
                return new ReformatResult(fullOutput, warningList, null, false);

            try
            {
                document.Save(fullOutput);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return new ReformatResult(fullOutput, warningList, new[] { "Export failed: " + ex.Message }, false);
            }

            return new ReformatResult(fullOutput, warningList, null, true);
        }

        /// <summary>有 BOM 依 BOM 解碼，否則以嚴格 UTF-8 解碼（遇到非法位元組擲例外）。</summary>
        private static string DecodeStrict(byte[] bytes)
        {
            using (var stream = new MemoryStream(bytes))
            using (var reader = new StreamReader(stream, new UTF8Encoding(false, true), true))
            {
                return reader.ReadToEnd();
            }
        }

        private static ReformatResult ReformatFail(string outputPath, string message)
        {
            return new ReformatResult(outputPath, null, new[] { message }, false);
        }

        private static bool TryResolveOutputDirectory(
            string targetFolder,
            string ns,
            bool createNamespaceFolder,
            out string outputDirectory,
            out string error)
        {
            outputDirectory = string.Empty;
            error = null;

            if (string.IsNullOrWhiteSpace(targetFolder))
            {
                error = "Target output folder is required.";
                return false;
            }

            try
            {
                var fullTarget = Path.GetFullPath(targetFolder);
                outputDirectory = createNamespaceFolder ? Path.Combine(fullTarget, ns) : fullTarget;
                return true;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            {
                error = "Invalid target output folder path: " + ex.Message;
                return false;
            }
        }

        private static IList<ConfigSection> SelectSections(
            ConfigDocument document,
            IList<string> requestedNames,
            IList<string> errors)
        {
            if (requestedNames == null || requestedNames.Count == 0)
                return document.Sections;

            var wanted = new HashSet<string>(
                requestedNames.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()),
                StringComparer.OrdinalIgnoreCase);

            if (wanted.Count == 0)
                return document.Sections;

            var matched = document.Sections.Where(s => wanted.Contains(s.Name)).ToList();
            var matchedNames = new HashSet<string>(matched.Select(s => s.Name), StringComparer.OrdinalIgnoreCase);

            foreach (var name in wanted)
            {
                if (!matchedNames.Contains(name))
                {
                    errors.Add("Requested section not found: " + name);
                }
            }

            return matched;
        }

        private static BatchGenerationResult Fail(
            string ns,
            string outputDirectory,
            string message,
            IReadOnlyList<string> warnings = null)
        {
            return new BatchGenerationResult(
                ns,
                outputDirectory,
                warnings ?? Array.Empty<string>(),
                new[] { message },
                Array.Empty<SectionGenerationResult>());
        }
    }
}
