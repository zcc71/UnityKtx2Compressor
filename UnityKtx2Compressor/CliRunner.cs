using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;

namespace UnityKtx2Compressor
{
    internal static class CliRunner
    {
        private static readonly int DefaultParallelism = Math.Max(1, Math.Min(Environment.ProcessorCount, 8));

        internal static int Run(string[] args)
        {
            CliArgs cliArgs;
            string parseError;
            if (!TryParseArgs(args, out cliArgs, out parseError))
            {
                if (!string.IsNullOrWhiteSpace(parseError))
                {
                    Console.Error.WriteLine(parseError);
                    PrintUsage();
                    return 2;
                }

                PrintUsage();
                return 0;
            }

            if (!File.Exists(cliArgs.ToktxPath))
            {
                Console.Error.WriteLine("toktx.exe not found: " + cliArgs.ToktxPath);
                return 2;
            }

            if (!Directory.Exists(cliArgs.SourceDirectory))
            {
                Console.Error.WriteLine("Source directory not found: " + cliArgs.SourceDirectory);
                return 2;
            }

            var outputDirectory = string.IsNullOrWhiteSpace(cliArgs.OutputDirectory)
                ? Path.Combine(cliArgs.SourceDirectory, "KTX2Output")
                : cliArgs.OutputDirectory;

            Directory.CreateDirectory(outputDirectory);

            var options = new CompressionOptions
            {
                ToktxExecutablePath = Path.GetFullPath(cliArgs.ToktxPath),
                SourceDirectory = Path.GetFullPath(cliArgs.SourceDirectory),
                OutputDirectory = Path.GetFullPath(outputDirectory),
                Mode = cliArgs.Mode,
                Etc1sQualityLevel = cliArgs.Etc1sQualityLevel,
                UastcRdoLevel = cliArgs.UastcRdoLevel,
                GenerateMipmaps = cliArgs.GenerateMipmaps,
                ForceRebuild = cliArgs.ForceRebuild,
                WriteManifest = cliArgs.WriteManifest,
                MaxParallelism = cliArgs.MaxParallelism,
                RetryCount = cliArgs.RetryCount,
                WriteFailureList = cliArgs.WriteFailureList
            };

            List<string> files;
            try
            {
                files = MainForm.EnumerateInputFiles(options.SourceDirectory);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Failed to scan source directory: " + ex.Message);
                return 2;
            }

            if (files.Count == 0)
            {
                Console.WriteLine("No supported image files found.");
                return 0;
            }

            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "Start compression: {0} files | mode={1} | parallel={2} | retry={3}",
                files.Count,
                options.Mode,
                options.MaxParallelism,
                options.RetryCount));

            var progressLock = new object();
            var progress = new Progress<CompressionUpdate>(update =>
            {
                if (string.IsNullOrWhiteSpace(update.Message))
                {
                    return;
                }

                lock (progressLock)
                {
                    Console.WriteLine(update.Message);
                }
            });

            CompressionSummary summary;
            try
            {
                summary = MainForm.CompressFiles(files, options, progress, CancellationToken.None);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Compression failed: " + ex.Message);
                return 2;
            }

            if (options.WriteManifest)
            {
                var manifestPath = MainForm.WriteManifestFile(options.OutputDirectory, summary.ManifestEntries);
                Console.WriteLine("Manifest: " + manifestPath);
            }

            if (options.WriteFailureList && summary.FailedEntries.Count > 0)
            {
                var failedPath = MainForm.WriteFailureListFile(options.OutputDirectory, summary.FailedEntries);
                Console.WriteLine("Failed list: " + failedPath);
            }

            Console.WriteLine(string.Format(
                CultureInfo.InvariantCulture,
                "Done in {0:mm\\:ss}. OK={1}, Failed={2}, Skipped={3}",
                summary.Duration,
                summary.SuccessCount,
                summary.FailedCount,
                summary.SkippedCount));

            return summary.FailedCount > 0 ? 1 : 0;
        }

        private static bool TryParseArgs(string[] args, out CliArgs cliArgs, out string error)
        {
            cliArgs = new CliArgs
            {
                Mode = EncodeMode.Etc1s,
                Etc1sQualityLevel = 128,
                UastcRdoLevel = 1.50M,
                GenerateMipmaps = true,
                ForceRebuild = false,
                WriteManifest = true,
                MaxParallelism = DefaultParallelism,
                RetryCount = 1,
                WriteFailureList = true
            };

            error = null;

            for (var i = 0; i < args.Length; i++)
            {
                var token = (args[i] ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(token))
                {
                    continue;
                }

                switch (token.ToLowerInvariant())
                {
                    case "--help":
                    case "-h":
                    case "/?":
                        error = string.Empty;
                        return false;

                    case "--toktx":
                    {
                        string valueText;
                        if (!TryReadValue(args, ref i, token, out valueText, out error))
                        {
                            return false;
                        }

                        cliArgs.ToktxPath = valueText;

                        break;
                    }

                    case "--source":
                    {
                        string valueText;
                        if (!TryReadValue(args, ref i, token, out valueText, out error))
                        {
                            return false;
                        }

                        cliArgs.SourceDirectory = valueText;

                        break;
                    }

                    case "--output":
                    {
                        string valueText;
                        if (!TryReadValue(args, ref i, token, out valueText, out error))
                        {
                            return false;
                        }

                        cliArgs.OutputDirectory = valueText;

                        break;
                    }

                    case "--mode":
                    {
                        string modeText;
                        if (!TryReadValue(args, ref i, token, out modeText, out error))
                        {
                            return false;
                        }

                        if (string.Equals(modeText, "etc1s", StringComparison.OrdinalIgnoreCase))
                        {
                            cliArgs.Mode = EncodeMode.Etc1s;
                        }
                        else if (string.Equals(modeText, "uastc", StringComparison.OrdinalIgnoreCase))
                        {
                            cliArgs.Mode = EncodeMode.Uastc;
                        }
                        else
                        {
                            error = "Invalid value for --mode, expected etc1s|uastc.";
                            return false;
                        }

                        break;
                    }

                    case "--qlevel":
                    {
                        string valueText;
                        if (!TryReadValue(args, ref i, token, out valueText, out error))
                        {
                            return false;
                        }

                        int value;
                        if (!int.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) || value < 1 || value > 255)
                        {
                            error = "Invalid --qlevel, expected 1..255.";
                            return false;
                        }

                        cliArgs.Etc1sQualityLevel = value;
                        break;
                    }

                    case "--uastc-rdo":
                    {
                        string valueText;
                        if (!TryReadValue(args, ref i, token, out valueText, out error))
                        {
                            return false;
                        }

                        decimal value;
                        if (!decimal.TryParse(valueText, NumberStyles.Number, CultureInfo.InvariantCulture, out value) || value < 0 || value > 5)
                        {
                            error = "Invalid --uastc-rdo, expected 0..5.";
                            return false;
                        }

                        cliArgs.UastcRdoLevel = value;
                        break;
                    }

                    case "--parallel":
                    {
                        string valueText;
                        if (!TryReadValue(args, ref i, token, out valueText, out error))
                        {
                            return false;
                        }

                        int value;
                        if (!int.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) || value < 1 || value > 64)
                        {
                            error = "Invalid --parallel, expected 1..64.";
                            return false;
                        }

                        cliArgs.MaxParallelism = value;
                        break;
                    }

                    case "--retry":
                    {
                        string valueText;
                        if (!TryReadValue(args, ref i, token, out valueText, out error))
                        {
                            return false;
                        }

                        int value;
                        if (!int.TryParse(valueText, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) || value < 0 || value > 10)
                        {
                            error = "Invalid --retry, expected 0..10.";
                            return false;
                        }

                        cliArgs.RetryCount = value;
                        break;
                    }

                    case "--genmipmap":
                        cliArgs.GenerateMipmaps = true;
                        break;

                    case "--no-mipmap":
                        cliArgs.GenerateMipmaps = false;
                        break;

                    case "--force":
                        cliArgs.ForceRebuild = true;
                        break;

                    case "--manifest":
                        cliArgs.WriteManifest = true;
                        break;

                    case "--no-manifest":
                        cliArgs.WriteManifest = false;
                        break;

                    case "--failed-list":
                        cliArgs.WriteFailureList = true;
                        break;

                    case "--no-failed-list":
                        cliArgs.WriteFailureList = false;
                        break;

                    default:
                        error = "Unknown argument: " + token;
                        return false;
                }
            }

            if (string.IsNullOrWhiteSpace(cliArgs.ToktxPath))
            {
                error = "Missing required argument: --toktx <path-to-toktx.exe>";
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliArgs.SourceDirectory))
            {
                error = "Missing required argument: --source <unity-assets-folder>";
                return false;
            }

            return true;
        }

        private static bool TryReadValue(string[] args, ref int index, string optionName, out string value, out string error)
        {
            if (index + 1 >= args.Length)
            {
                value = string.Empty;
                error = "Missing value for " + optionName;
                return false;
            }

            var candidate = args[index + 1];
            if (string.IsNullOrWhiteSpace(candidate) || candidate.StartsWith("-", StringComparison.Ordinal))
            {
                value = string.Empty;
                error = "Missing value for " + optionName;
                return false;
            }

            value = candidate.Trim();
            error = null;
            index++;
            return true;
        }

        private static void PrintUsage()
        {
            Console.WriteLine("UnityKtx2Compressor CLI");
            Console.WriteLine("Usage:");
            Console.WriteLine("  UnityKtx2Compressor.exe --toktx <path> --source <dir> [options]");
            Console.WriteLine();
            Console.WriteLine("Required:");
            Console.WriteLine("  --toktx <path>             Path to toktx.exe");
            Console.WriteLine("  --source <dir>             Source directory (Unity Assets folder)");
            Console.WriteLine();
            Console.WriteLine("Optional:");
            Console.WriteLine("  --output <dir>             Output directory (default: <source>/KTX2Output)");
            Console.WriteLine("  --mode <etc1s|uastc>       Encoding mode (default: etc1s)");
            Console.WriteLine("  --qlevel <1..255>          ETC1S quality level (default: 128)");
            Console.WriteLine("  --uastc-rdo <0..5>         UASTC RDO level (default: 1.5)");
            Console.WriteLine("  --parallel <1..64>         Parallel jobs (default: CPU capped at 8)");
            Console.WriteLine("  --retry <0..10>            Retry count per failed file (default: 1)");
            Console.WriteLine("  --genmipmap                Enable mipmaps (default: enabled)");
            Console.WriteLine("  --no-mipmap                Disable mipmaps");
            Console.WriteLine("  --force                    Rebuild all files");
            Console.WriteLine("  --manifest | --no-manifest Enable/disable manifest output");
            Console.WriteLine("  --failed-list | --no-failed-list Enable/disable failed list output");
            Console.WriteLine("  --help                     Show this help");
        }

        private sealed class CliArgs
        {
            public string ToktxPath { get; set; }

            public string SourceDirectory { get; set; }

            public string OutputDirectory { get; set; }

            public EncodeMode Mode { get; set; }

            public int Etc1sQualityLevel { get; set; }

            public decimal UastcRdoLevel { get; set; }

            public bool GenerateMipmaps { get; set; }

            public bool ForceRebuild { get; set; }

            public bool WriteManifest { get; set; }

            public int MaxParallelism { get; set; }

            public int RetryCount { get; set; }

            public bool WriteFailureList { get; set; }
        }
    }
}
