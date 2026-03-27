using System;
using System.IO;

namespace ZipTool.Core.Outputs
{
    public sealed class FileShareOutputProvider : IOutputProvider
    {
        public void Publish(Core.CommandLineOptions options, string zipPath)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(zipPath)) throw new ArgumentNullException(nameof(zipPath));
            if (!File.Exists(zipPath)) throw new FileNotFoundException("Created zip not found", zipPath);

            if (string.IsNullOrWhiteSpace(options.OutputTarget))
                throw new ArgumentException("OutputTarget is required for filesShare output");

            // OutputTarget may be a UNC path (\\server\share) or local folder path.
            var folder = options.OutputTarget.Trim();
            Directory.CreateDirectory(folder);

            var destinationPath = Path.Combine(folder, options.ZipFileName);
            File.Copy(zipPath, destinationPath, overwrite: true);

            Console.WriteLine($"Copied zip to share destination {destinationPath}");
        }
    }
}
