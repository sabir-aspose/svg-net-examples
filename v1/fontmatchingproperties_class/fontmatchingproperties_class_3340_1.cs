using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Fonts;

class MyFontMatcher : FontMatcher
{
    // Called when the engine cannot find a suitable font in the lookup folders.
    public override ITrueTypeFont MatchFontFallback(FontMatchingProperties props, int charCode)
    {
        Console.WriteLine($"Char code: {charCode}");
        Console.WriteLine("Requested families : " + string.Join(", ", props.FontFamilies));
        Console.WriteLine($"Style   : {props.FontStyle}");
        Console.WriteLine($"Weight  : {props.FontWeight}");
        Console.WriteLine($"Stretch : {props.FontStretch}");

        // No custom font supplied – let the renderer continue with its normal search.
        return null;
    }
}

class Program
{
    static void Main()
    {
        // 1️⃣ Set up folders that contain TrueType fonts.
        var fontsSettings = new FontsSettings();
        fontsSettings.SetFontsLookupFolder(@"C:\MyFonts");   // <-- your font folder

        // 2️⃣ Plug the custom matcher into the settings.
        fontsSettings.FontMatcher = new MyFontMatcher();

        // 3️⃣ Load an SVG and render it (the matcher will be invoked automatically).
        var document = new SvgDocument(@"sample.svg");
        var renderer = new SvgRenderer(document);
        renderer.Settings.Fonts = fontsSettings;   // apply the font settings
        renderer.RenderToFile(@"output.png");
    }
}
