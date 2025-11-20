using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom.Css;             // IMediaList and related CSS interfaces

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a @media rule.
        //    (Replace the path with a real file that has a media list, e.g. @media screen, print { … })
        var doc = new SvgDocument("sample.svg");

        // 2. Obtain the first style sheet attached to the document.
        //    Every SvgDocument has a StyleSheets collection.
        var styleSheet = doc.StyleSheets[0];

        // 3. Get the MediaList of that style sheet.
        //    The Media property implements IMediaList.
        IMediaList mediaList = styleSheet.Media;

        // 4. Show the original media list.
        Console.WriteLine("Original media list: " + mediaList.MediaText);
        // Example output: "screen, print"

        // 5. Remove the medium "print" from the list.
        mediaList.DeleteMedium("print");

        // 6. Verify that the medium was removed.
        Console.WriteLine("After DeleteMedium(\"print\"): " + mediaList.MediaText);
        // Expected output: "screen"

        // 7. (Optional) Save the modified SVG back to disk.
        doc.Save("sample_modified.svg");
    }
}
