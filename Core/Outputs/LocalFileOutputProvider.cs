using System;
using System.IO;

namespace ZipTool.Core.Outputs
{
    public sealed class LocalFileOutputProvider : IOutputProvider
    {
        public void Publish(Core.CommandLineOptions options, string zipPath)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(zipPath)) throw new ArgumentNullException(nameof(zipPath));
            if (!File.Exists(zipPath)) throw new FileNotFoundException("Created zip not found", zipPath);

            var folder = options.OutputTarget ?? throw new ArgumentException("Output target path is required for localFile");
            Directory.CreateDirectory(folder);

            var destinationPath = Path.Combine(folder, options.ZipFileName);
            File.Copy(zipPath, destinationPath, overwrite: true);

            Console.WriteLine($"Saved zip file to {destinationPath}");
        }
    }
}
