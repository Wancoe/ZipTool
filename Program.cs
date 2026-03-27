using System.Globalization;
using ZipTool.Core;
using ZipTool.Core.Outputs;

// Main entry point for the app, showing a clear CLI interface.
// This is designed for C# 14/.NET 10 and follows simple SOLID patterns.

Console.WriteLine("ZipTool v1.0.0");

try
{
    var arguments = CommandLineOptions.Parse(args);
    var zipService = new ZipService();
    var outputManager = new OutputManager();

    var tempZip = zipService.CreateZip(arguments);

    outputManager.Publish(arguments, tempZip);

    Console.WriteLine($"Operation completed successfully. Output location: {arguments.OutputTarget}");
}
catch (ArgumentException ex)
{
    Console.WriteLine("Argument error: " + ex.Message);
    CommandLineOptions.PrintHelp();
    return;
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
    return;
}


