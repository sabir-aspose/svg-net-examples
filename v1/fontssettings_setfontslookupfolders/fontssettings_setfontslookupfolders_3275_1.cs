using System;
using Aspose.Svg;               // core namespace
using Aspose.Svg.Rendering;    // for FontsSettings (belongs to Aspose.Svg)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a FontsSettings instance
        var fontsSettings = new FontsSettings();

        // 2️⃣ List the folders that contain your custom fonts
        string[] fontFolders = new[]
        {
            @"C:\MyProject\Resources\Fonts",   // first folder
            @"D:\Shared\Fonts"                // second folder
        };

        // 3️⃣ Register the folders (non‑recursive by default)
        fontsSettings.SetFontsLookupFolders(fontFolders);

        // 4️⃣ (optional) Verify what was stored
        foreach (var folder in fontsSettings.GetFontsLookupFolders())
        {
            Console.WriteLine($"Registered font folder: {folder}");
        }

        // From this point any SVG rendering performed with Aspose.SVG
        // will use the fonts found in the folders above.
    }
}
