using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a new preserve‑aspect‑ratio object
        var preserve = new SVGPreserveAspectRatio();

        // Use the default alignment (e.g., xMidYMid) and set meet‑or‑slice to "slice"
        preserve.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_SLICE;

        // Show the resulting string representation (e.g., "xMidYMid slice")
        Console.WriteLine(preserve.ToString());

        // Example of applying it to an SVG element (e.g., <svg> root)
        // (Assuming you have an SVG document loaded or created)
        var doc = new SVGDocument();
        doc.Root.PreserveAspectRatio = preserve;

        // Save the document (optional)
        doc.Save("output.svg");
    }
}
