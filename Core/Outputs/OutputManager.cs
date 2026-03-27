using System;

namespace ZipTool.Core.Outputs
{
    public sealed class OutputManager
    {
        public void Publish(CommandLineOptions options, string zipPath)
        {
            if (options == null) throw new ArgumentNullException(nameof(options));

            IOutputProvider provider = options.Output switch
            {
                OutputMode.LocalFile => new LocalFileOutputProvider(),
                OutputMode.FileShare => new FileShareOutputProvider(),
                OutputMode.Smtp => new SmtpOutputProvider(),
                _ => throw new ArgumentOutOfRangeException(nameof(options.Output), "Unsupported output mode"),
            };

            provider.Publish(options, zipPath);
        }
    }
}
