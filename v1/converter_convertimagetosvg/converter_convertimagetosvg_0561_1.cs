using System;
using Aspose.Svg;                     // ImageVectorizerConfiguration lives here
using Aspose.Svg.Converters;          // Converter class

class Program
{
    static void Main()
    {
        // 1. Configure the vectorizer – default settings are fine for a quick demo
        var config = new ImageVectorizerConfiguration();

        // 2. Path to the raster image you want to convert
        string sourceImage = @"C:\Images\photo.jpg";

        // 3. Destination SVG file
        string outputSvg = @"C:\Images\photo.svg";

        // 4. Perform the conversion
        Converter.ConvertImageToSVG(config, sourceImage, outputSvg);

        Console.WriteLine($"Raster image converted to SVG: {outputSvg}");
    }
}
