using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;   // contains ITrueTypeFont

class Program
{
    static void Main()
    {
        // 1. Load or create a TrueType font (the actual loading method is
        //    provided by Aspose.SVG – here we just show the variable).
        ITrueTypeFont myFont = LoadMyFont();   // <-- obtain an ITrueTypeFont instance

        // 2. Create a new graphics context.
        GraphicContext gc = new GraphicContext();

        // 3. Assign the font, size and style you want to use.
        gc.Font      = myFont;   // the TrueType font
        gc.FontSize  = 32f;       // points
        gc.FontStyle = WebFontStyle.Normal;

        // 4. (Optional) Show the settings – in a real scenario the context
        //    would be passed to a Device to render SVG text.
        Console.WriteLine($"Font set to: {gc.Font.FamilyName}");
        Console.WriteLine($"Size: {gc.FontSize} pt, Style: {gc.FontStyle}");
    }

    // Placeholder – replace with the actual Aspose.SVG call that loads a font file.
    static ITrueTypeFont LoadMyFont()
    {
        // Example (not shown in the provided docs):
        // return new TrueTypeFont("C:\\Fonts\\OpenSans-Regular.ttf");
        throw new NotImplementedException("Load a TrueType font using Aspose.SVG API.");
    }
}
