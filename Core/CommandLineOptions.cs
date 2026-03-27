using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ZipTool.Core
{
    public enum OutputMode
    {
        LocalFile,
        FileShare,
        Smtp,
    }

    public sealed class CommandLineOptions
    {
        public required string SourceFolder { get; init; }
        public required string ZipFileName { get; init; }
        public IReadOnlyList<string> ExcludeExtensions { get; init; } = Array.Empty<string>();
        public IReadOnlyList<string> ExcludeDirectories { get; init; } = Array.Empty<string>();
        public IReadOnlyList<string> ExcludeFileNames { get; init; } = Array.Empty<string>();
        public required OutputMode Output { get; init; }
        public string? OutputTarget { get; init; }

        // SMTP-specific
        public string? SmtpHost { get; init; }
        public int SmtpPort { get; init; } = 25;
        public bool SmtpUseSsl { get; init; }
        public string? SmtpFrom { get; init; }
        public string? SmtpTo { get; init; }
        public string? SmtpUser { get; init; }
        public string? SmtpPassword { get; init; }

        public static CommandLineOptions Parse(string[] args)
        {
            if (args.Length == 0)
                throw new ArgumentException("No arguments specified.");

            var map = ParseArgs(args);

            var source = GetRequired(map, "--source");
            var zipFile = GetRequired(map, "--zip");
            var outputMode = ParseOutputMode(GetRequired(map, "--output"));
            var outputTarget = map.GetValueOrDefault("--target");

            if (!Directory.Exists(source))
                throw new ArgumentException($"Source folder does not exist: {source}");

            if (outputMode != OutputMode.Smtp && string.IsNullOrWhiteSpace(outputTarget))
                throw new ArgumentException("--target is required for localFile and filesShare outputs.");

            if (outputMode == OutputMode.Smtp)
            {
                var from = GetRequired(map, "--smtp-from");
                var to = GetRequired(map, "--smtp-to");
                var host = GetRequired(map, "--smtp-host");

                var portText = map.GetValueOrDefault("--smtp-port");
                var port = int.TryParse(portText, out var p) ? p : 25;

                return new CommandLineOptions
                {
                    SourceFolder = source,
                    ZipFileName = zipFile,
                    Output = outputMode,
                    OutputTarget = outputTarget ?? string.Empty,
                    ExcludeExtensions = Split(map.GetValueOrDefault("--exclude-ext")),
                    ExcludeDirectories = Split(map.GetValueOrDefault("--exclude-dir")),
                    ExcludeFileNames = Split(map.GetValueOrDefault("--exclude-files")),
                    SmtpHost = host,
                    SmtpPort = port,
                    SmtpUseSsl = bool.TryParse(map.GetValueOrDefault("--smtp-ssl"), out var ssl) && ssl,
                    SmtpFrom = from,
                    SmtpTo = to,
                    SmtpUser = map.GetValueOrDefault("--smtp-user"),
                    SmtpPassword = map.GetValueOrDefault("--smtp-password"),
                };
            }

            return new CommandLineOptions
            {
                SourceFolder = source,
                ZipFileName = zipFile,
                Output = outputMode,
                OutputTarget = outputTarget,
                ExcludeExtensions = Split(map.GetValueOrDefault("--exclude-ext")),
                ExcludeDirectories = Split(map.GetValueOrDefault("--exclude-dir")),
                ExcludeFileNames = Split(map.GetValueOrDefault("--exclude-files")),
            };
        }

        private static string GetRequired(Dictionary<string, string> map, string key)
        {
            if (!map.TryGetValue(key, out var value) || string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"Missing required argument: {key}");

            return value.Trim();
        }

        private static OutputMode ParseOutputMode(string raw)
        {
            return raw.Trim().ToLowerInvariant() switch
            {
                "localfile" => OutputMode.LocalFile,
                "fileshare" => OutputMode.FileShare,
                "smtp" => OutputMode.Smtp,
                _ => throw new ArgumentException($"Unknown output mode: {raw}. Use localFile, filesShare or SMTP."),
            };
        }

        private static Dictionary<string, string> ParseArgs(string[] args)
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < args.Length; i++)
            {
                var token = args[i];
                if (!token.StartsWith("--"))
                    throw new ArgumentException($"Unexpected token: {token}. Use --flag value.");

                var value = string.Empty;
                if (i + 1 < args.Length && !args[i + 1].StartsWith("--"))
                {
                    value = args[++i];
                }

                map[token] = value;
            }

            return map;
        }

        private static IReadOnlyList<string> Split(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return Array.Empty<string>();

            return input.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .Where(p => p.Length > 0)
                .ToArray();
        }

        public static void PrintHelp()
        {
            Console.WriteLine("Usage:");
            Console.WriteLine(@"  ZipTool --source C:\\temp --zip final.zip --output localFile --target C:\\output");
            Console.WriteLine("  --exclude-ext .bmp,.jpg --exclude-dir .git,node_modules --exclude-files README.md,secret.txt");
            Console.WriteLine("  --output localFile|filesShare|smtp");
            Console.WriteLine("  --target <path or share> (not required for smtp)");
            Console.WriteLine("SMTP flags: --smtp-host --smtp-port --smtp-from --smtp-to --smtp-ssl true|false --smtp-user --smtp-password");
        }
    }
}
