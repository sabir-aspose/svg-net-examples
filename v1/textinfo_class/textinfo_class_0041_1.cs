using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Fonts;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains some <text> elements
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a renderer (the default one renders to a bitmap)
        var renderer = new SvgRenderer();

        // 3. Render the document – the renderer internally uses a GraphicContext
        renderer.Render(svgDoc);

        // 4. After rendering, obtain the TextInfo from the GraphicContext
        TextInfo textInfo = renderer.GraphicContext.TextInfo;

        // 5. The GlyphInfos collection holds one entry per rendered glyph
        IList<GlyphInfo> glyphs = textInfo.GlyphInfos;

        Console.WriteLine($"Rendered glyph count: {glyphs.Count}");
        // (optional) iterate and inspect individual glyphs if needed
        // foreach (var g in glyphs) { Console.WriteLine(g); }
    }
}
