using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Fonts;

class MyFallbackMatcher : FontMatcher
{
    // Path to a font that you want to use as a universal fallback.
    private const string FallbackFontPath = @"C:\Fonts\fallback.ttf";

    public override byte[] MatchFontFallback(FontMatchingProperties props, int charCode)
    {
        // You could inspect props.FontFamilies, props.FontStyle, props.FontWeight, etc.
        // For this simple demo we always return the same fallback font.
        if (File.Exists(FallbackFontPath))
            return File.ReadAllBytes(FallbackFontPath);

        // No fallback available → let the renderer keep the glyph missing.
        return null;
    }
}

class Program
{
    static void Main()
    {
        // 1. Create a FontsSettings instance and plug in the custom matcher.
        var fontsSettings = new FontsSettings
        {
            FontMatcher = new MyFallbackMatcher()
        };

        // (Optional) Add folders that contain your regular fonts.
        fontsSettings.SetFontsLookupFolder(@"C:\Fonts\Regular");

        // 2. Load an SVG document.
        var doc = new SvgDocument(@"C:\Input\sample.svg");

        // 3. Attach the fonts settings to the document.
        //    (SvgDocument has a FontsSettings property in the Aspose.SVG API.)
        doc.FontsSettings = fontsSettings;

        // 4. Render the SVG to PNG (or any other format).
        var renderOptions = new Aspose.Svg.Rendering.SvgRenderingOptions();
        doc.Save(@"C:\Output\sample.png", renderOptions);
    }
}
