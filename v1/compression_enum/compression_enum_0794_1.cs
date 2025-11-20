using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;   // contains the Compression enum

class Program
{
    static void Main()
    {
        // Choose the compression you need for the TIFF output
        Compression tiffCompression = Compression.LZW;

        // Example usage: display the selected option
        Console.WriteLine($"Selected TIFF compression: {tiffCompression}");

        // In a real rendering scenario you would pass `tiffCompression`
        // to the ImageDevice (or related rendering options) when saving
        // an SVG document as a TIFF file.
        // e.g.:
        // var device = new ImageDevice(..., tiffCompression);
        // device.Render(svgDocument);
    }
}
