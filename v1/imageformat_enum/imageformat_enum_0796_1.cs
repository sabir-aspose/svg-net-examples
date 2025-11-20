using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDocument = new SvgDocument("sample.svg");

        // 2. Choose the desired output format (e.g., PNG)
        ImageFormat format = ImageFormat.Png;   // Jpeg, Bmp, Gif, Tiff, Webp are also available

        // 3. Create rendering options and assign the format
        var options = new ImageRenderingOptions
        {
            // The property that accepts the enum is called ImageFormat
            ImageFormat = format
        };

        // 4. Render the SVG to an image file
        using (var device = new ImageDevice("output." + format.ToString().ToLower(), options))
        {
            device.Render(svgDocument);
        }

        Console.WriteLine($"SVG has been rendered as {format}.");
    }
}
