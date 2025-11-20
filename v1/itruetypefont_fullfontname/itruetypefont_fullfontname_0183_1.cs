using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG document (any SVG that uses a font)
        var document = new SvgDocument("sample.svg");

        // Create a rendering context for the document
        var renderingOptions = new RenderingOptions();
        var graphicContext = new GraphicContext(document, renderingOptions);

        // The font that the renderer will use for text
        ITrueTypeFont trueTypeFont = graphicContext.Font;

        // Retrieve the full font name (Family + Subfamily)
        string fullName = trueTypeFont.FullFontName;

        Console.WriteLine($"Full font name used for rendering: {fullName}");
    }
}
