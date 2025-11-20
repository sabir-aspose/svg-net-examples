using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Css;   // contains IStyleSheet, IMediaList, etc.

class Program
{
    static void Main()
    {
        // Load an SVG file that contains at least one style sheet
        var doc = new SvgDocument("input.svg");

        // Get the first style sheet (index 0).  A document may have several.
        IStyleSheet styleSheet = doc.StyleSheets[0];

        // -----------------------------------------------------------------
        // 1. Read the current media list
        // -----------------------------------------------------------------
        IMediaList mediaList = styleSheet.Media;
        Console.WriteLine("Original media list: " + mediaList.MediaText);
        // Example output: "screen"

        // -----------------------------------------------------------------
        // 2. Add another medium (e.g., make the sheet also apply to print)
        // -----------------------------------------------------------------
        mediaList.AppendMedium("print");

        // Verify the change
        Console.WriteLine("Updated media list : " + mediaList.MediaText);
        // Example output: "screen, print"

        // (Optional) Save the modified SVG
        doc.Save("output.svg");
    }
}
