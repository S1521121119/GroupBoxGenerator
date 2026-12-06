using IniUiGenerator.Core;
using System;
using System.Drawing;
using System.Linq;

namespace IniUiGenerator.Cli
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            var parsed = CliOptions.Parse(args);
            if (parsed.Status == CliParseStatus.Help)
            {
                Console.WriteLine(CliOptions.UsageText());
                return 0;
            }

            if (parsed.Status == CliParseStatus.Error)
            {
                Console.Error.WriteLine("ERROR: " + parsed.ErrorMessage);
                Console.Error.WriteLine("Use --help to see usage.");
                return 2;
            }

            var cli = parsed.Options;
            if (!CliOptions.TryCreateFont(cli.FontSpec, out Font font, out string fontError))
            {
                Console.Error.WriteLine("ERROR: " + fontError);
                return 2;
            }

            using (font)
            {
                var genOptions = new GenerationOptions
                {
                    Namespace = cli.Namespace,
                    Sections = cli.Sections.Count > 0 ? cli.Sections : null,
                    Font = font,
                    CreateNamespaceFolder = cli.CreateNamespaceFolder,
                    CreateSectionFolder = cli.CreateSectionFolder,
                    Overwrite = cli.Overwrite,
                    EmitScriptXml = cli.EmitScriptXml,
                    ContinueOnError = cli.ContinueOnError,
                    DryRun = cli.DryRun
                };

                var result = IniUiEngine.GenerateFromFile(cli.InputPath, cli.OutputFolder, genOptions);
                PrintResult(result, cli);
                return result.Succeeded ? 0 : 1;
            }
        }

        private static void PrintResult(BatchGenerationResult result, CliOptions cli)
        {
            if (result.ParseWarnings.Count > 0)
            {
                if (cli.Verbose)
                {
                    foreach (var warning in result.ParseWarnings)
                    {
                        Console.WriteLine("WARN: " + warning);
                    }
                }
                else
                {
                    Console.WriteLine("Parse warnings: " + result.ParseWarnings.Count + " (use -v to list)");
                }
            }

            foreach (var error in result.Errors)
            {
                Console.Error.WriteLine("ERROR: " + error);
            }

            foreach (var section in result.Sections)
            {
                if (!section.Succeeded)
                {
                    foreach (var error in section.Errors)
                    {
                        Console.Error.WriteLine("ERROR [" + section.SectionName + "]: " + error);
                    }
                    continue;
                }

                if (cli.Verbose)
                {
                    var verb = cli.DryRun ? "WOULD WRITE " : "WROTE ";
                    foreach (var path in section.WrittenFiles)
                    {
                        Console.WriteLine(verb + path);
                    }
                }
            }

            var succeededSections = result.Sections.Count(s => s.Succeeded);
            var totalFiles = result.Sections.Sum(s => s.WrittenFiles.Count);
            var mode = cli.DryRun ? "Dry-run complete" : "Generated";

            if (totalFiles > 0 || result.Succeeded)
            {
                Console.WriteLine(string.Format(
                    "{0}: {1}/{2} section(s), {3} file(s) -> {4} (namespace {5})",
                    mode,
                    succeededSections,
                    result.Sections.Count,
                    totalFiles,
                    result.OutputDirectory,
                    result.Namespace));
            }
            else if (result.Sections.Count > 0)
            {
                Console.Error.WriteLine(string.Format(
                    "Aborted: 0/{0} section(s) written.",
                    result.Sections.Count));
            }
        }
    }
}
