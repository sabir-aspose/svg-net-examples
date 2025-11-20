using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;   // for bitmap rendering

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that has a <text> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Prepare rendering options (bitmap output in this case).
        var renderOpts = new ImageRenderingOptions
        {
            // optional: set output size, background, etc.
            Width = 500,
            Height = 200
        };

        // 3. Render the SVG – the renderer returns a TextInfo object.
        //    (The TextInfo is attached to the rendering result.)
        var renderer = new SvgRenderer(renderOpts);
        renderer.Render(doc);

        // 4. Access glyph information.
        TextInfo textInfo = renderer.TextInfo;          // contains glyph data
        foreach (GlyphInfo glyph in textInfo.GlyphInfos) // IList<GlyphInfo>
        {
            Console.WriteLine(
                $"Glyph '{glyph.StringRepresentation}' – Width: {glyph.Width} pt");
        }

        // (Optional) Save the rendered bitmap.
        renderer.Save("output.png");
    }
}
