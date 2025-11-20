using System;
using Aspose.Svg;
using Aspose.Svg.Converters;   // Converter and ImageVectorizerConfiguration

class Program
{
    static void Main()
    {
        // 1️⃣  Create a default configuration for the vectorizer.
        var config = new ImageVectorizerConfiguration();

        // 2️⃣  Paths to the source raster image and the SVG we want to create.
        string sourceImage = @"C:\Images\photo.png";
        string outputSvg   = @"C:\Images\photo.svg";

        // 3️⃣  Perform the conversion.
        Converter.ConvertImageToSVG(config, sourceImage, outputSvg);

        Console.WriteLine($"Image converted to SVG: {outputSvg}");
    }
}
