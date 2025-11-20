using System;
using Aspose.Svg.IO;          // IFile lives in this namespace
using Aspose.Svg;             // general Aspose.SVG namespace (if needed)

class Program
{
    static void Main()
    {
        // Create an IFile instance that points to an existing SVG file.
        // The concrete class that implements IFile is Aspose.Svg.IO.File.
        IFile svgFile = new File("sample.svg");

        // Retrieve the last‑modified time (milliseconds since Unix epoch)
        long lastModifiedMs = svgFile.LastModified;

        // Convert to a .NET DateTime for human‑readable output
        DateTimeOffset dto = DateTimeOffset.FromUnixTimeMilliseconds(lastModifiedMs);
        DateTime utcTime = dto.UtcDateTime;

        Console.WriteLine($"File name      : {svgFile.Name}");
        Console.WriteLine($"Last modified  : {utcTime:yyyy-MM-dd HH:mm:ss} UTC");
        Console.WriteLine($"Milliseconds   : {lastModifiedMs}");
    }
}
