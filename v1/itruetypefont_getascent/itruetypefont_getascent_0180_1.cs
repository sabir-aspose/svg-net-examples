using System;
using Aspose.Svg.Drawing;          // Namespace that contains ITrueTypeFont
// other Aspose.Svg namespaces you may need (e.g., Aspose.Svg.Loading)

class Program
{
    static void Main()
    {
        // 1️⃣ Load an SVG document that references a TrueType font.
        //    (The exact loading code depends on your scenario – the important part is that you obtain an ITrueTypeFont instance.)
        //    For illustration we assume the font is already available:
        ITrueTypeFont trueTypeFont = GetTrueTypeFontFromYourSvg(); // <-- replace with real code

        // 2️⃣ Choose the font size you want to work with (in points).
        float fontSize = 12f;

        // 3️⃣ Get the ascent for that size.
        float ascent = trueTypeFont.GetAscent(fontSize);

        // 4️⃣ Use the value – here we simply write it to the console.
        Console.WriteLine($"Ascent of \"{trueTypeFont.FamilyName}\" at {fontSize} pt = {ascent} pt");
    }

    // Placeholder – in a real program you would obtain the font from an SVG document,
    // a font collection, or by loading a .ttf file via Aspose.SVG APIs.
    static ITrueTypeFont GetTrueTypeFontFromYourSvg()
    {
        throw new NotImplementedException("Replace with code that returns an ITrueTypeFont instance.");
    }
}
