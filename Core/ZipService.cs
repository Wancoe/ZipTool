using System;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace ZipTool.Core
{
    public sealed class ZipService
    {
        // Build the resulting zip file in a temporary location before passing it to output providers.
        public string CreateZip(CommandLineOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            var sourceDirectory = Path.GetFullPath(options.SourceFolder);
            if (!Directory.Exists(sourceDirectory))
                throw new DirectoryNotFoundException($"Source folder was not found: {sourceDirectory}");

            var targetZipPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".zip");

            using (var zipStream = new FileStream(targetZipPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var archive = new ZipArchive(zipStream, ZipArchiveMode.Create))
            {
                AddDirectoryToArchive(sourceDirectory, sourceDirectory, archive, options);
            }

            return targetZipPath;
        }

        private void AddDirectoryToArchive(string rootPath, string currentPath, ZipArchive archive, CommandLineOptions options)
        {
            foreach (var directory in Directory.GetDirectories(currentPath))
            {
                var directoryName = Path.GetFileName(directory);

                // Exclude directories by name.
                if (IsDirectoryExcluded(directory, options))
                    continue;

                AddDirectoryToArchive(rootPath, directory, archive, options);
            }

            foreach (var file in Directory.GetFiles(currentPath))
            {
                if (IsFileExcluded(file, options))
                    continue;

                var relativePath = Path.GetRelativePath(rootPath, file);

                // Create folder entries implicitly through file entries.
                var zipEntry = archive.CreateEntry(relativePath.Replace(Path.DirectorySeparatorChar, '/'));
                using var fileStream = File.OpenRead(file);
                using var entryStream = zipEntry.Open();
                fileStream.CopyTo(entryStream);
            }
        }

        private bool IsDirectoryExcluded(string directory, CommandLineOptions options)
        {
            if (options.ExcludeDirectories == null || options.ExcludeDirectories.Count == 0)
                return false;

            var normalizedDirectory = directory.TrimEnd(Path.DirectorySeparatorChar).ToLowerInvariant();

            foreach (var exclusion in options.ExcludeDirectories)
            {
                if (string.IsNullOrWhiteSpace(exclusion))
                    continue;

                var value = exclusion.Trim().ToLowerInvariant();

                if (normalizedDirectory.EndsWith(value, StringComparison.OrdinalIgnoreCase) ||
                    normalizedDirectory.Contains(Path.DirectorySeparatorChar + value + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsFileExcluded(string filePath, CommandLineOptions options)
        {
            if (options.ExcludeExtensions != null && options.ExcludeExtensions.Any())
            {
                var extension = Path.GetExtension(filePath);
                if (!string.IsNullOrWhiteSpace(extension) &&
                    options.ExcludeExtensions.Any(e => string.Equals(e.Trim(), extension, StringComparison.OrdinalIgnoreCase)))
                {
                    return true;
                }
            }

            if (options.ExcludeFileNames != null && options.ExcludeFileNames.Any())
            {
                var fileName = Path.GetFileName(filePath);
                if (options.ExcludeFileNames.Any(n => string.Equals(n.Trim(), fileName, StringComparison.OrdinalIgnoreCase)))
                    return true;
            }

            return false;
        }
    }
}
