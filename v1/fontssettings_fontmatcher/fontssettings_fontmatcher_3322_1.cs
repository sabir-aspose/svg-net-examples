using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Fonts;

class Program
{
    // 1️⃣  Custom matcher – returns a built‑in fallback font when needed
    class MyFontMatcher : FontMatcher
    {
        public override byte[] MatchFontFallback(FontMatchingProperties props, int charCode)
        {
            // Example: for any missing glyph use a local “Arial.ttf” file.
            // In a real scenario you could inspect props.FontWeight, FontStyle, etc.
            const string fallbackPath = @"C:\FallbackFonts\Arial.ttf";

            // Load the font file as a byte[] (quick demo – no error handling)
            return System.IO.File.ReadAllBytes(fallbackPath);
        }
    }

    static void Main()
    {
        // 2️⃣  Create and configure FontsSettings
        var fontsSettings = new FontsSettings();

        // Folder that contains the normal fonts you want Aspose.SVG to use first
        fontsSettings.SetFontsLookupFolder(@"C:\MyProject\Fonts");

        // Plug‑in the custom matcher
        fontsSettings.FontMatcher = new MyFontMatcher();

        // 3️⃣  Use the settings when loading/rendering an SVG
        // (the constructor that accepts FontsSettings is part of the public API)
        var svgDoc = new SvgDocument("sample.svg", fontsSettings);

        // Render (or any other operation) – the renderer will call MyFontMatcher
        // automatically if it cannot find a suitable font in the lookup folder.
        svgDoc.RenderToFile("output.png");
    }
}
