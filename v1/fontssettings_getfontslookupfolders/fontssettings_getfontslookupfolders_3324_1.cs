using System;
using Aspose.Svg;                     // core namespace
using Aspose.Svg.Rendering;           // for rendering‑related classes (if needed)

class Program
{
    static void Main()
    {
        // 1. Create a default configuration (or obtain one from a builder)
        Configuration cfg = new Configuration();

        // 2. Add a folder that contains TrueType/OpenType fonts.
        //    You can also use SetFontsLookupFolders(string[]) for several folders.
        cfg.FontsSettings.SetFontsLookupFolder(@"C:\MyFonts", recursive: true);

        // 3. Retrieve the list of folders that the library will search.
        string[] lookupFolders = cfg.FontsSettings.GetFontsLookupFolders();

        // 4. Show the result – useful for debugging or logging.
        Console.WriteLine("Fonts lookup folders used by Aspose.SVG:");
        foreach (var folder in lookupFolders)
            Console.WriteLine($"  {folder}");
    }
}
