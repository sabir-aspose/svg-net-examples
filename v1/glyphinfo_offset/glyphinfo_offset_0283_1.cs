using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var doc = new SvgDocument("input.svg");

        // 2. Prepare rendering options and a TextInfo holder
        var renderOptions = new RenderingOptions();
        var textInfo = new TextInfo();               // collects glyph data
        renderOptions.TextInfo = textInfo;

        // 3. Render to a bitmap (or any other format) – the rendering populates TextInfo
        doc.RenderToBitmap("output.png", renderOptions);

        // 4. Examine the collected glyph information
        Console.WriteLine("Glyph information (character : offset in points)");
        foreach (var glyph in textInfo.GlyphInfos)
        {
            // GlyphInfo.Offset – distance to the next glyph
            Console.WriteLine($"{glyph.StringRepresentation} : {glyph.Offset}");
        }
    }
}
