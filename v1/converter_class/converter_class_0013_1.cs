using System;
using Aspose.Svg;
using Aspose.Svg.Converters;
using Aspose.Svg.Converters.ImageVectorizer;   // namespace that contains ImageVectorizerConfiguration

class Program
{
    static void Main()
    {
        // 1. Configure the vectorizer (default settings are fine for a simple demo)
        var config = new ImageVectorizerConfiguration();

        // 2. Path to the source raster image
        string sourceImage = @"C:\Images\photo.jpg";

        // 3. Destination SVG file
        string outputSvg = @"C:\Images\photo_converted.svg";

        // 4. Perform the conversion
        Converter.ConvertImageToSVG(config, sourceImage, outputSvg);

        Console.WriteLine($"Image converted to SVG: {outputSvg}");
    }
}
