using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Render the document (any rendering target – here we just need the TextInfo)
        var renderOptions = new RenderingOptions();          // default options
        var renderer      = new SvgRenderer(svgDoc, renderOptions);
        renderer.Render();                                   // performs the rendering pass

        // 3. Obtain the TextInfo that contains the list of rendered glyphs
        TextInfo textInfo = renderer.TextInfo;

        // 4. Walk through each GlyphInfo and print its string representation
        foreach (GlyphInfo glyph in textInfo.GlyphInfos)
        {
            // GlyphInfo.ToString() returns a concise description of the glyph
            Console.WriteLine(glyph.ToString());
        }
    }
}
