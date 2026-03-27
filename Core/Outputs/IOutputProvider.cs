using System;

namespace ZipTool.Core.Outputs
{
    public interface IOutputProvider
    {
        /// <summary>
        /// Publishes the final zipped file to the target location specified in options.
        /// </summary>
        /// <param name="options">Command line options that include destination data</param>
        /// <param name="zipPath">Local path of the generated ZIP file</param>
        void Publish(Core.CommandLineOptions options, string zipPath);
    }
}
