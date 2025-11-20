using System;
using Aspose.Svg.Drawing;      // WebFontStyle
using Aspose.Svg.Rendering;    // GraphicContext

class Program
{
    static void Main()
    {
        // Create a rendering context (no document needed for this demo)
        var gc = new GraphicContext();

        // Apply a combined style: Bold + Italic
        gc.FontStyle = WebFontStyle.Bold | WebFontStyle.Italic;

        // Verify the value
        Console.WriteLine($"Current FontStyle: {gc.FontStyle}");
        // Output: Current FontStyle: Bold, Italic
    }
}
