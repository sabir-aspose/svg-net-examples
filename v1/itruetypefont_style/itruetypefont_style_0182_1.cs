using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;   // ITrueTypeFont and WebFontStyle live here

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (replace with your own path)
        var svgDocument = new SVGDocument("sample.svg");

        // 2. Create a rendering context for the document
        var renderingOptions = new RenderingOptions();
        var graphicContext = new GraphicContext(renderingOptions);

        // 3. Retrieve the TrueType font that the context will use.
        //    (If no font has been set, Font will be null – this is just for demo.)
        ITrueTypeFont trueTypeFont = graphicContext.Font;

        if (trueTypeFont != null)
        {
            // 4. Read the combined font style
            WebFontStyle style = trueTypeFont.Style;

            Console.WriteLine($"Font family : {trueTypeFont.FamilyName}");
            Console.WriteLine($"Full name   : {trueTypeFont.FullFontName}");
            Console.WriteLine($"Style       : {style}");
        }
        else
        {
            Console.WriteLine("No TrueType font is assigned to the GraphicContext.");
        }
    }
}
