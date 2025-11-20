using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a new preserve‑aspect‑ratio object
        var preserve = new SVGPreserveAspectRatio();

        // Choose the "slice" rule – the drawing will fill the viewport
        preserve.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_SLICE;

        // (optional) you can also set the alignment – here we keep the default
        // preserve.Align = SVGPreserveAspectRatio.SVG_ALIGN_XMID_YMID; // not shown in context

        // Show the resulting string representation
        Console.WriteLine("PreserveAspectRatio = " + preserve.ToString());

        // Example of applying it to an SVG document (if you have one)
        // var doc = new SVGDocument("input.svg");
        // doc.RootElement.PreserveAspectRatio = preserve;
        // doc.Save("output.svg");
    }
}
