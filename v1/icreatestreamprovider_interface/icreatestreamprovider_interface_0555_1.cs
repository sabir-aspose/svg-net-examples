using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.IO;

class Program
{
    static void Main()
    {
        // Input SVG file (relative to the current directory)
        string svgPath = "sample.svg";

        // Configure where the rendered file will be written
        var streamProvider = new FileCreateStreamProvider
        {
            Directory = @"C:\Temp\SvgOutput", // target folder
            Name      = "sample-output"      // base file name (without extension)
        };

        // Rendering options – default ImageSaveOptions (PNG is the default image format)
        var saveOptions = new ImageSaveOptions();

        // Perform the conversion; the provider supplies the output stream
        Converter.ConvertSVG(svgPath, saveOptions, streamProvider);

        Console.WriteLine("SVG has been converted and saved to: " +
                          $"{streamProvider.Directory}\\{streamProvider.Name}.png");
    }
}
