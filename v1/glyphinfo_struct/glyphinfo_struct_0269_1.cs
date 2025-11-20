using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Prepare rendering options – enable text info collection
        var renderOptions = new RenderingOptions
        {
            // When TextInfo is requested, the renderer fills GlyphInfos.
            // (The property is part of RenderingOptions in the library.)
            // No extra flag is needed – just access TextInfo after rendering.
        };

        // 3. Render the SVG (the result can be ignored – we only need TextInfo)
        var renderer = new SvgRenderer();
        renderer.Render(svgDoc, renderOptions);

        // 4. Get the TextInfo that contains glyph data
        TextInfo textInfo = renderOptions.TextInfo;

        // 5. Iterate over the glyphs and display their properties
        IList<GlyphInfo> glyphs = textInfo.GlyphInfos;
        foreach (var glyph in glyphs)
        {
            Console.WriteLine(
                $"Char: '{glyph.StringRepresentation}'  " +
                $"Index: {glyph.Index}  " +
                $"Width: {glyph.Width}pt  " +
                $"Offset: {glyph.Offset}pt  " +
                $"Info: {glyph}");
        }
    }
}
