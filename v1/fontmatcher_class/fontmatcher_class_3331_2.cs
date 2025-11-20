using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Fonts;

class MyFallbackMatcher : FontMatcher
{
    // Called when no font in the lookup folders can render the character.
    public override byte[] MatchFontFallback(FontMatchingProperties props, int charCode)
    {
        // Example: always fall back to a local “Arial.ttf” that we ship with the app.
        // In a real scenario you could inspect props.FontFamilies, props.FontWeight, etc.
        const string fallbackPath = @"C:\MyFonts\Arial.ttf";
        return File.Exists(fallbackPath) ? File.ReadAllBytes(fallbackPath) : null;
    }
}

class Program
{
    static void Main()
    {
        // 1. Load the SVG to be rendered
        var doc = new SVGDocument(@"C:\Input\sample.svg");

        // 2. Configure font handling
        var fonts = new FontsSettings();
        fonts.SetFontsLookupFolder(@"C:\SystemFonts");   // normal lookup folders
        fonts.FontMatcher = new MyFallbackMatcher();    // our custom fallback logic

        // 3. Create a renderer that uses the above font settings
        var renderer = new SvgRenderer(doc);
        renderer.Configuration.Fonts = fonts;           // attach the settings

        // 4. Render to a PNG (or any other supported format)
        using (var bitmap = renderer.RenderToBitmap())
        {
            bitmap.Save(@"C:\Output\sample.png");
        }
    }
}
