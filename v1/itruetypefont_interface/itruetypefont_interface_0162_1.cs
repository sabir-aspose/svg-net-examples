using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;      // ITrueTypeFont
using Aspose.Svg.Rendering;    // GraphicContext

class Program
{
    static void Main()
    {
        // 1. Load an SVG document.
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a renderer and obtain its GraphicContext.
        var renderer = new SvgRenderer();                     // renderer for SVG
        var graphicContext = renderer.CreateGraphicContext(svgDoc);

        // 3. Get the TrueType font that the context will use.
        ITrueTypeFont ttFont = graphicContext.Font;

        if (ttFont != null)
        {
            Console.WriteLine($"Family name   : {ttFont.FamilyName}");
            Console.WriteLine($"Full name     : {ttFont.FullFontName}");
            Console.WriteLine($"Sub‑family    : {ttFont.SubFamilyName}");
            Console.WriteLine($"Style         : {ttFont.Style}");
            Console.WriteLine($"Data size (B) : {ttFont.DataSize}");
        }
        else
        {
            Console.WriteLine("No TrueType font is associated with the GraphicContext.");
        }
    }
}
