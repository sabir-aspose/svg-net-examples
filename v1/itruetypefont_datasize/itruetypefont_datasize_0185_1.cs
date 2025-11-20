using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // Load an SVG that uses a TrueType font
        var svgDoc = new SVGDocument("sample.svg");

        // The SVGDocument exposes the collection of fonts used in the file.
        // Each font implements ITrueTypeFont when it is a TrueType font.
        foreach (ITrueTypeFont ttFont in svgDoc.Fonts)
        {
            // Size of the raw font data (bytes)
            float bytes = ttFont.DataSize;

            Console.WriteLine($"Font family : {ttFont.FamilyName}");
            Console.WriteLine($"Data size   : {bytes} bytes");
        }
    }
}
