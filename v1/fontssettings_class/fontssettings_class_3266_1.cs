using System;
using Aspose.Svg;
using Aspose.Svg.Rendering.Fonts;

class Program
{
    static void Main()
    {
        // 1. Create a FontsSettings instance
        FontsSettings fontsSettings = new FontsSettings();

        // 2. Tell Aspose.SVG where to look for TrueType fonts
        //    (you can pass a single folder or an array of folders)
        fontsSettings.SetFontsLookupFolder(@"C:\MyFonts");               // single folder
        // fontsSettings.SetFontsLookupFolders(new[] { @"C:\MyFonts", @"D:\MoreFonts" });

        // 3. (Optional) Inspect the folders that are currently registered
        string[] folders = fontsSettings.GetFontsLookupFolders();
        Console.WriteLine("Fonts lookup folders:");
        foreach (var f in folders) Console.WriteLine($"  {f}");

        // 4. (Optional) Provide a custom fallback matcher
        fontsSettings.FontMatcher = new MyFallbackMatcher();

        // The FontsSettings object can now be passed to the Aspose.SVG rendering
        // pipeline (e.g., via a configuration builder – not shown here).
    }
}

// ------------------------------------------------------------------
// Example of a custom matcher – only needed if you want special fallback logic.
class MyFallbackMatcher : FontMatcher
{
    // Called when no font is found in the lookup folders.
    // Return null to indicate that no fallback font is available.
    public override ITrueTypeFont MatchFontFallback(FontMatchingProperties props, int charCode)
    {
        // Simple example: always return null (no fallback).
        return null;
    }
}
