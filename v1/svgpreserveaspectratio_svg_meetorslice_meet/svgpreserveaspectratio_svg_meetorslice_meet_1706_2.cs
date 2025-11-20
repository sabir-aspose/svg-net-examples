using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a new preserve‑aspect‑ratio object
        var preserve = new SVGPreserveAspectRatio();

        // Apply the “meet” rule
        preserve.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;

        // (Optional) display the textual representation
        Console.WriteLine("PreserveAspectRatio = " + preserve.ToString());

        // Example of applying it to an SVG document (if you have one)
        // var doc = new SVGDocument("input.svg");
        // doc.RootElement.PreserveAspectRatio = preserve;
        // doc.Save("output.svg");
    }
}
