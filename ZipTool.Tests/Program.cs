using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using ZipTool.Core;

namespace ZipTool.Tests
{
    public static class Program
    {
        public static int Main()
        {
            try
            {
                RunCreateZipTest();
                RunParseOptionsTest();

                Console.WriteLine("All tests passed.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test failed: {ex}");
                return 1;
            }
        }

        private static void RunCreateZipTest()
        {
            using var tempDir = new TempDirectory();
            var includeFile = Path.Combine(tempDir.Path, "keep.txt");
            var excludeFile = Path.Combine(tempDir.Path, "bad.bmp");
            File.WriteAllText(includeFile, "keep");
            File.WriteAllText(excludeFile, "remove");

            var options = new CommandLineOptions
            {
                SourceFolder = tempDir.Path,
                ZipFileName = "tasks.zip",
                Output = OutputMode.LocalFile,
                OutputTarget = tempDir.Path,
                ExcludeExtensions = new[] { ".bmp" },
            };

            var svc = new ZipService();
            var resultZip = svc.CreateZip(options);
            if (!File.Exists(resultZip)) throw new Exception("Zip file was not created.");

            using var archive = ZipFile.OpenRead(resultZip);
            if (!archive.Entries.Any(e => e.FullName == "keep.txt")) throw new Exception("Expected keep.txt in archive.");
            if (archive.Entries.Any(e => e.FullName == "bad.bmp")) throw new Exception("Unexpected bad.bmp in archive.");

            Console.WriteLine("RunCreateZipTest passed.");
        }

        private static void RunParseOptionsTest()
        {
            var args = new[]
            {
                "--source", "C:\\temp",
                "--zip", "final.zip",
                "--output", "localFile",
                "--target", "C:\\result",
                "--exclude-ext", ".bmp,.jpg"
            };

            var options = CommandLineOptions.Parse(args);
            if (options.SourceFolder != "C:\\temp") throw new Exception("SourceFolder wrong");
            if (options.ZipFileName != "final.zip") throw new Exception("ZipFileName wrong");
            if (options.Output != OutputMode.LocalFile) throw new Exception("Output mode wrong");
            if (!options.ExcludeExtensions.Contains(".bmp") || !options.ExcludeExtensions.Contains(".jpg"))
                throw new Exception("ExcludeExtensions wrong");

            Console.WriteLine("RunParseOptionsTest passed.");
        }
    }

    internal sealed class TempDirectory : IDisposable
    {
        public string Path { get; }

        public TempDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
