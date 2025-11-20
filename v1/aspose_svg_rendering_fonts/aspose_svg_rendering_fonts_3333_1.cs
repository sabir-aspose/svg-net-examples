using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Fonts;
using Aspose.Svg.Rendering;          // for GraphicContext, SvgRenderer, etc.

class MyFontMatcher : FontMatcher
{
    // Called when no font is found in the lookup folders.
    public override ITrueTypeFont MatchFontFallback(FontMatchingProperties props, int charCode)
    {
        // Simple fallback: always use a local TrueType file.
        // Replace the path with a font that exists on your machine.
        string fallbackPath = @"C:\Fonts\NotoSans-Regular.ttf";
        return new TrueTypeFont(fallbackPath);
    }
}

class Program
{
    static void Main()
    {
        // 1️⃣ Configure font handling
        var fonts = new FontsSettings();
        fonts.SetFontsLookupFolder(@"C:\Windows\Fonts");   // standard system folder
        fonts.FontMatcher = new MyFontMatcher();          // plug‑in our matcher

        // 2️⃣ Load an SVG document
        var doc = new SvgDocument("sample.svg");

        // 3️⃣ Render the SVG – the renderer will use the settings above
        var renderer = new SvgRenderer(doc);
        renderer.FontsSettings = fonts;                    // apply the custom settings
        renderer.RenderToFile("output.png");
    }
}
