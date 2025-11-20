using System;
using Aspose.Svg;                 // Core namespace
using Aspose.Svg.Rendering;      // For rendering (optional)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a FontsSettings instance
        var fontsSettings = new FontsSettings();

        // 2️⃣ Tell Aspose.SVG to search the folder "C:\MyFonts"
        //    (set recursive = true if you also want sub‑folders)
        fontsSettings.SetFontsLookupFolder(@"C:\MyFonts", recursive: true);

        // 3️⃣ Verify that the folder was added
        string[] folders = fontsSettings.GetFontsLookupFolders();
        Console.WriteLine("Fonts lookup folders:");
        foreach (var f in folders) Console.WriteLine($"  {f}");

        // 4️⃣ Use the settings when loading/rendering an SVG
        //    (the Configuration class is part of Aspose.SVG – it accepts FontsSettings)
        var config = new Configuration { FontsSettings = fontsSettings };
        var document = new SvgDocument(config);
        document.Load(@"C:\Samples\sample.svg");

        // 5️⃣ Render to PNG (optional – shows that the fonts are now available)
        var renderer = new SvgRenderer(document);
        renderer.RenderToFile(@"C:\Output\sample.png");
    }
}
