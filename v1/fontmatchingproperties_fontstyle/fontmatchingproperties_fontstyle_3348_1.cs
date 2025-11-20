using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Fonts;

class ItalicFallbackMatcher : FontMatcher
{
    // Called when the normal lookup cannot find a suitable font.
    public override FontInfo MatchFontFallback(FontMatchingProperties props, int charCode)
    {
        // Show the style that the SVG asked for
        Console.WriteLine($"Requested style: {props.FontStyle}");

        // If the SVG asked for italic (or oblique) we return a known italic font.
        if (props.FontStyle.Equals("italic", StringComparison.OrdinalIgnoreCase) ||
            props.FontStyle.Equals("oblique", StringComparison.OrdinalIgnoreCase))
        {
            // Path to a local italic TTF/OTF file (adjust to your environment)
            string italicFontPath = @"C:\Fonts\OpenSans-Italic.ttf";

            // FontInfo tells Aspose.SVG which font file to use.
            return new FontInfo(italicFontPath);
        }

        // For other styles fall back to the default mechanism (return null).
        return null;
    }
}

class Program
{
    static void Main()
    {
        // 1️⃣ Configure font handling
        var fontsSettings = new FontsSettings();
        fontsSettings.FontMatcher = new ItalicFallbackMatcher();

        // (optional) add a folder that contains your fonts
        fontsSettings.SetFontsLookupFolder(@"C:\Fonts");

        // 2️⃣ Load an SVG that uses italic text
        var svgDoc = new SvgDocument(@"sample.svg");   // sample.svg contains <text style="font-style:italic">…

        // 3️⃣ Render the SVG to PNG using the custom settings
        var renderer = new SvgRenderer(svgDoc);
        renderer.Settings.Fonts = fontsSettings;   // apply our font settings
        renderer.Save(@"output.png", new PngDevice());

        Console.WriteLine("Rendering finished.");
    }
}
