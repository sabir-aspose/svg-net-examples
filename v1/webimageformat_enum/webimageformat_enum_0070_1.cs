using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;
using Aspose.Svg.Drawing;          // <-- WebImageFormat lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var svgDocument = new SvgDocument("sample.svg");

        // 2. Choose a web‑image format (could come from user input, config, etc.)
        WebImageFormat webFormat = WebImageFormat.Png;   // <-- any member of the enum

        // 3. Convert WebImageFormat to the rendering ImageFormat enum
        ImageFormat renderFormat = webFormat switch
        {
            WebImageFormat.Jpeg => ImageFormat.Jpeg,
            WebImageFormat.Png  => ImageFormat.Png,
            WebImageFormat.Bmp  => ImageFormat.Bmp,
            WebImageFormat.Gif  => ImageFormat.Gif,
            WebImageFormat.Webp => ImageFormat.Webp,
            WebImageFormat.Tiff => ImageFormat.Tiff,
            _ => throw new NotSupportedException($"Format {webFormat} is not supported for rendering.")
        };

        // 4. Render the SVG to the chosen raster format
        using var device = new ImageDevice(svgDocument, renderFormat);
        device.Render();

        // 5. Save the output file (extension matches the format)
        string outPath = $"output.{webFormat.ToString().ToLower()}";
        device.Save(outPath);
        Console.WriteLine($"SVG rendered to {outPath}");
    }
}
