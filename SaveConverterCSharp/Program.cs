namespace SaveConverterCSharp;

using System;
using System.IO;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.Error.WriteLine("Usage: SaveConverter <file>");
            return 1;
        }

        var inputPath = args[0];

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found: {inputPath}");
            return 1;
        }

        try
        {
            var buffer = File.ReadAllBytes(inputPath);
            var ext = Path.GetExtension(inputPath).ToLowerInvariant();

            var type = SaveDetector.DetectSaveType(buffer);
            Console.WriteLine($"Detected save type: {type.ToFriendlyString()}");

            if (type == SaveType.Unknown)
            {
                Console.Error.WriteLine("Cannot infer save type.");
                return 1;
            }

            var outputPath = GetOutputPath(inputPath, ext);

            switch (ext)
            {
                case ".srm":
                {
                    Console.WriteLine("Converting SRM -> SAV...");
                    var raw = SaveExtractor.ExtractRawSave(buffer, type);
                    File.WriteAllBytes(outputPath, raw);
                    break;
                }
                case ".sav":
                {
                    Console.WriteLine("Converting SAV → SRM...");
                    var container = SavePacker.PackToContainer(buffer, type);
                    File.WriteAllBytes(outputPath, container);
                    break;
                }
                default:
                    Console.Error.WriteLine("Unknown file extension. Expected .sav or .srm");
                    return 1;
            }

            Console.WriteLine($"Output written to: {outputPath}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Fatal error: {ex.Message}");
            return 1;
        }
    }

    private static string GetOutputPath(string inputPath, string ext)
    {
        var baseName = Path.Combine(
            Path.GetDirectoryName(inputPath) ?? "",
            Path.GetFileNameWithoutExtension(inputPath)
        );

        return ext switch
        {
            ".srm" => baseName + ".sav",
            ".sav" => baseName + ".srm",
            _      => baseName + ".out"
        };
    }
}
