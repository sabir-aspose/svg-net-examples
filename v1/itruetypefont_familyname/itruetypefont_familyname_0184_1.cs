using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG file (any file that references a TrueType font)
        var svgDoc = new SvgDocument("sample.svg");

        // Create a rendering context – this holds the font that will be used
        var graphicContext = new GraphicContext();

        // The font that the context will use for text rendering
        ITrueTypeFont ttFont = graphicContext.Font;

        // Print the family name of the TrueType font
        Console.WriteLine($"TrueType font family: {ttFont.FamilyName}");
    }
}
