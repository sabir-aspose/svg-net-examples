using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG that contains text)
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a rendering context – this gives us access to the GraphicContext
        var renderer = new SvgRenderer();
        var graphicContext = renderer.CreateGraphicContext();

        // 3. Assign the document’s default graphic context (fonts are resolved here)
        graphicContext.Font = svgDoc.DefaultFont;   // ITrueTypeFont instance

        // 4. Read the SubFamilyName of the resolved TrueType font
        string subFamily = graphicContext.Font?.SubFamilyName ?? "No font loaded";

        // 5. Output the result
        Console.WriteLine($"Subfamily name of the font: {subFamily}");
    }
}
