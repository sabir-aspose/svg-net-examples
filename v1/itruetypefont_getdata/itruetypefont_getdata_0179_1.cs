using System;
using System.IO;
using Aspose.Svg.Drawing;      // ITrueTypeFont, WebFontStyle
using Aspose.Svg.Rendering;    // GraphicContext

class Program
{
    static void Main()
    {
        // 1. Create a rendering context (normally you get this from a renderer)
        var gc = new GraphicContext();

        // 2. Assume a TrueType font has already been assigned to the context.
        //    In a real scenario you would load an SVG, parse <font-face>, etc.
        ITrueTypeFont font = gc.Font;   // ITrueTypeFont instance

        if (font == null)
        {
            Console.WriteLine("No font is attached to the GraphicContext.");
            return;
        }

        // 3. Open the stream that holds the font data.
        using (Stream fontStream = font.GetData())
        {
            // 4. Save the stream to a .ttf file.
            const string outPath = "extracted-font.ttf";
            using (FileStream file = File.Create(outPath))
                fontStream.CopyTo(file);

            Console.WriteLine($"Font saved to '{outPath}'.");
            Console.WriteLine($"Family: {font.FamilyName}");
            Console.WriteLine($"Full name: {font.FullFontName}");
            Console.WriteLine($"Data size: {font.DataSize} bytes");
        }
    }
}
