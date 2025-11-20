using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // Load an SVG that contains some text.
        var svgDoc = new SvgDocument("sample.svg");

        // Render the document – the renderer fills a TextInfo object.
        var renderer = new SvgRenderer();
        TextInfo textInfo = renderer.Render(svgDoc);   // <-- renderer returns TextInfo

        // Iterate over the glyphs that were drawn.
        IList<GlyphInfo> glyphs = textInfo.GlyphInfos;
        foreach (var g in glyphs)
        {
            Console.WriteLine(
                $"Char: '{g.StringRepresentation}', Index: {g.Index}, " +
                $"Offset: {g.Offset}pt, Width: {g.Width}pt");
        }
    }
}
