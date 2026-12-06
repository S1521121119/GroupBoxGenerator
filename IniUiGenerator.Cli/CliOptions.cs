using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace IniUiGenerator.Cli
{
    internal enum CliParseStatus
    {
        Ok,
        Help,
        Error
    }

    internal sealed class CliOptions
    {
        public string InputPath { get; set; }
        public string OutputFolder { get; set; }
        public string Namespace { get; set; }
        public List<string> Sections { get; } = new List<string>();
        public bool CreateNamespaceFolder { get; set; } = true;
        public bool CreateSectionFolder { get; set; } = true;
        public bool Overwrite { get; set; } = true;
        public bool EmitScriptXml { get; set; }
        public bool ContinueOnError { get; set; }
        public bool DryRun { get; set; }
        public string FontSpec { get; set; }
        public bool Verbose { get; set; }

        public static CliParseResult Parse(string[] args)
        {
            if (args == null || args.Length == 0)
            {
                return CliParseResult.Fail("Missing required argument: <iniFilePath>.");
            }

            var options = new CliOptions();

            for (var i = 0; i < args.Length; i++)
            {
                var raw = args[i];
                if (string.IsNullOrEmpty(raw)) continue;

                SplitOption(raw, out string flag, out string inlineValue);

                switch (flag)
                {
                    case "-h":
                    case "--help":
                    case "-?":
                        return CliParseResult.ShowHelp();

                    case "-i":
                    case "--input":
                        if (!TryTakeValue(args, ref i, inlineValue, flag, out string inputPath, out string inputError))
                            return CliParseResult.Fail(inputError);
                        if (options.InputPath != null)
                            return CliParseResult.Fail("Input file specified more than once.");
                        options.InputPath = inputPath;
                        break;

                    case "-o":
                    case "--output":
                        if (!TryTakeValue(args, ref i, inlineValue, flag, out string outputFolder, out string outputError))
                            return CliParseResult.Fail(outputError);
                        options.OutputFolder = outputFolder;
                        break;

                    case "-n":
                    case "--namespace":
                        if (!TryTakeValue(args, ref i, inlineValue, flag, out string ns, out string nsError))
                            return CliParseResult.Fail(nsError);
                        options.Namespace = ns;
                        break;

                    case "-s":
                    case "--section":
                    case "--sections":
                        if (!TryTakeValue(args, ref i, inlineValue, flag, out string sectionArg, out string secError))
                            return CliParseResult.Fail(secError);
                        if (AddSections(options.Sections, sectionArg) == 0)
                            return CliParseResult.Fail("Option " + flag + " requires at least one non-empty section name.");
                        break;

                    case "-f":
                    case "--font":
                        if (!TryTakeValue(args, ref i, inlineValue, flag, out string fontSpec, out string fontError))
                            return CliParseResult.Fail(fontError);
                        options.FontSpec = fontSpec;
                        break;

                    case "--no-ns-folder":
                        if (inlineValue != null) return CliParseResult.Fail(flag + " does not take a value.");
                        options.CreateNamespaceFolder = false;
                        break;

                    case "--flat":
                        if (inlineValue != null) return CliParseResult.Fail(flag + " does not take a value.");
                        options.CreateSectionFolder = false;
                        break;

                    case "--emit-script":
                        if (inlineValue != null) return CliParseResult.Fail(flag + " does not take a value.");
                        options.EmitScriptXml = true;
                        break;

                    case "--no-overwrite":
                        if (inlineValue != null) return CliParseResult.Fail(flag + " does not take a value.");
                        options.Overwrite = false;
                        break;

                    case "--continue-on-error":
                        if (inlineValue != null) return CliParseResult.Fail(flag + " does not take a value.");
                        options.ContinueOnError = true;
                        break;

                    case "--dry-run":
                        if (inlineValue != null) return CliParseResult.Fail(flag + " does not take a value.");
                        options.DryRun = true;
                        break;

                    case "-v":
                    case "--verbose":
                        if (inlineValue != null) return CliParseResult.Fail(flag + " does not take a value.");
                        options.Verbose = true;
                        break;

                    default:
                        if (raw.StartsWith("-", StringComparison.Ordinal))
                            return CliParseResult.Fail("Unknown option: " + raw);
                        if (options.InputPath != null)
                            return CliParseResult.Fail("Input file specified more than once: " + raw);
                        if (string.IsNullOrWhiteSpace(raw))
                            return CliParseResult.Fail("Input file path cannot be empty.");
                        options.InputPath = raw;
                        break;
                }
            }

            if (string.IsNullOrWhiteSpace(options.InputPath))
                return CliParseResult.Fail("Missing required argument: <iniFilePath>.");

            if (string.IsNullOrWhiteSpace(options.OutputFolder))
            {
                try
                {
                    options.OutputFolder = Path.GetDirectoryName(Path.GetFullPath(options.InputPath));
                }
                catch (ArgumentException ex)
                {
                    return CliParseResult.Fail("Invalid input path '" + options.InputPath + "': " + ex.Message);
                }
                catch (NotSupportedException ex)
                {
                    return CliParseResult.Fail("Invalid input path '" + options.InputPath + "': " + ex.Message);
                }
            }

            return CliParseResult.Success(options);
        }

        public static bool TryCreateFont(string fontSpec, out Font font, out string error)
        {
            font = null;
            error = null;

            if (string.IsNullOrWhiteSpace(fontSpec)) return true;

            var parts = fontSpec.Split(':');
            if (parts.Length > 2)
            {
                error = "Invalid --font format '" + fontSpec + "'. Expected '<Family>' or '<Family>:<Size>'.";
                return false;
            }

            var family = parts[0].Trim();
            if (string.IsNullOrEmpty(family))
            {
                error = "Font family name cannot be empty.";
                return false;
            }

            float size = 9f;
            if (parts.Length == 2)
            {
                if (!float.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out size) ||
                    float.IsNaN(size) || float.IsInfinity(size) || !(size > 0f && size <= 72f))
                {
                    error = "Invalid font size '" + parts[1].Trim() + "'. Expected a number in (0, 72].";
                    return false;
                }
            }

            try
            {
                font = new Font(family, size);
                return true;
            }
            catch (ArgumentException ex)
            {
                error = "Invalid font '" + fontSpec + "': " + ex.Message;
                return false;
            }
        }

        public static string UsageText()
        {
            return string.Join(Environment.NewLine, new[]
            {
                "IniUiGenerator CLI - Generate WinForms Controls, Settings, and Binders from an INI file.",
                string.Empty,
                "Usage:",
                "  IniUiGenerator.Cli <iniFilePath> [-o <targetFolder>] [options]",
                "  IniUiGenerator.Cli -i <iniFilePath> [-o <targetFolder>] [options]",
                string.Empty,
                "Required:",
                "  <iniFilePath>               Path to the input .ini file (positional).",
                "  -i, --input <path>          Same as <iniFilePath>; use either one, not both.",
                string.Empty,
                "Options:",
                "  -o, --output <dir>          Target output directory (default: the input file's directory).",
                "  -n, --namespace <ns>        C# namespace for generated code (default: derived from INI filename).",
                "  -s, --section <names>       Only generate specified section(s). Comma-separated or repeatable.",
                "      --no-ns-folder          Write directly under <dir> instead of <dir>/<Namespace>.",
                "      --flat                  Write files without per-section <BaseName> subfolders.",
                "      --emit-script           Also write <BaseName>.gbscript.xml alongside generated .cs files.",
                "      --no-overwrite          Fail if any target file already exists.",
                "      --continue-on-error     Skip invalid sections and still export valid ones.",
                "      --dry-run               Parse and validate without creating directories or writing files.",
                "  -f, --font <family[:size]>  Layout measurement font, e.g. \"Microsoft Sans Serif:9\".",
                "  -v, --verbose               Print parse warnings and every output file path.",
                "  -h, --help                  Show this help message."
            });
        }

        private static void SplitOption(string raw, out string flag, out string inlineValue)
        {
            if (raw.StartsWith("--", StringComparison.Ordinal))
            {
                var eq = raw.IndexOf('=');
                if (eq > 0)
                {
                    flag = raw.Substring(0, eq);
                    inlineValue = raw.Substring(eq + 1);
                    return;
                }
            }

            flag = raw;
            inlineValue = null;
        }

        private static bool TryTakeValue(
            string[] args,
            ref int index,
            string inlineValue,
            string flag,
            out string value,
            out string error)
        {
            if (inlineValue != null)
            {
                if (string.IsNullOrWhiteSpace(inlineValue))
                {
                    value = null;
                    error = "Option " + flag + " requires a non-empty value.";
                    return false;
                }

                value = inlineValue;
                error = null;
                return true;
            }

            if (index + 1 >= args.Length)
            {
                value = null;
                error = "Option " + flag + " requires a value.";
                return false;
            }

            var next = args[++index];
            if (string.IsNullOrWhiteSpace(next))
            {
                value = null;
                error = "Option " + flag + " requires a non-empty value.";
                return false;
            }

            value = next;
            error = null;
            return true;
        }

        private static int AddSections(List<string> target, string raw)
        {
            var added = 0;
            foreach (var part in raw.Split(','))
            {
                var trimmed = part.Trim();
                if (trimmed.Length > 0)
                {
                    target.Add(trimmed);
                    added++;
                }
            }

            return added;
        }
    }

    internal sealed class CliParseResult
    {
        private CliParseResult(CliParseStatus status, CliOptions options, string errorMessage)
        {
            Status = status;
            Options = options;
            ErrorMessage = errorMessage;
        }

        public CliParseStatus Status { get; }
        public CliOptions Options { get; }
        public string ErrorMessage { get; }

        public static CliParseResult Success(CliOptions options) => new CliParseResult(CliParseStatus.Ok, options, null);
        public static CliParseResult ShowHelp() => new CliParseResult(CliParseStatus.Help, null, null);
        public static CliParseResult Fail(string message) => new CliParseResult(CliParseStatus.Error, null, message);
    }
}
