using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG file.
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a renderer (the default raster renderer).
        var renderer = new SvgRenderer();

        // 3. Render the document – this populates TextInfo with glyph data.
        renderer.Render(svgDoc);

        // 4. Get the TextInfo that contains information about rendered glyphs.
        TextInfo textInfo = renderer.TextInfo;   // TextInfo is filled after Render()

        // 5. Iterate over each GlyphInfo and output its string representation.
        foreach (GlyphInfo glyph in textInfo.GlyphInfos)
        {
            Console.WriteLine($"Glyph index {glyph.Index}: \"{glyph.StringRepresentation}\"");
        }
    }
}
