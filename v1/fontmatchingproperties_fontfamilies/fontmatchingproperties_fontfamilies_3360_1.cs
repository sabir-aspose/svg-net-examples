using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Rendering.Fonts;

class MyFallbackMatcher : FontMatcher
{
    // Called when the engine cannot find a font in the lookup folders.
    public override byte[] MatchFontFallback(FontMatchingProperties props, int charCode)
    {
        // 1️⃣ Show which families the SVG requested
        Console.WriteLine("Requested families:");
        foreach (string family in props.FontFamilies)
            Console.WriteLine($"  - {family}");

        // 2️⃣ Simple fallback: use a built‑in TrueType font file you ship with the app
        // (replace the path with a real .ttf on your machine)
        const string fallbackFontPath = @"C:\Fonts\Arial.ttf";
        return System.IO.File.ReadAllBytes(fallbackFontPath);
    }
}

class Program
{
    static void Main()
    {
        // ① Load an SVG that references a font family that is not installed
        var document = new SVGDocument(@"sample.svg");

        // ② Configure font handling
        var fontsSettings = new FontsSettings();
        fontsSettings.FontMatcher = new MyFallbackMatcher();   // plug‑in our matcher
        // (optional) add folders that contain real fonts
        // fontsSettings.SetFontsLookupFolder(@"C:\Windows\Fonts");

        // ③ Render the SVG – the matcher will be invoked automatically
        var renderer = new Aspose.Svg.Rendering.SvgRenderer(document);
        renderer.Settings.Fonts = fontsSettings;
        renderer.RenderToFile(@"output.png");
    }
}
