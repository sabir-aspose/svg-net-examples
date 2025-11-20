using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;   // for ITrueTypeFont if you want to set a custom font

class Program
{
    static void Main()
    {
        // Load an SVG document (any simple SVG will do)
        var document = new SVGDocument("sample.svg");

        // Create a renderer and obtain its GraphicContext
        var renderer = new SvgRenderer(document);
        GraphicContext gc = renderer.GraphicContext;

        // Set the desired font style – e.g., Italic
        gc.FontStyle = WebFontStyle.Italic;   // WebFontStyle is the enum used by FontStyle

        // (Optional) you can also set size or a specific TrueType font:
        // gc.FontSize = 24f;
        // gc.Font = document.Fonts.GetFont("Arial");   // ITrueTypeFont instance

        // Render the SVG to a PNG file (or any other supported format)
        renderer.Save("output.png");

        Console.WriteLine("SVG rendered with FontStyle = Italic.");
    }
}
