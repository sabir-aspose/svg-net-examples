using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGPreserveAspectRatio

class Program
{
    static void Main()
    {
        // Create a new preserve‑aspect‑ratio object
        SVGPreserveAspectRatio par = new SVGPreserveAspectRatio();

        // Use the xMaxYMid alignment constant
        par.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMAXYMID;

        // (optional) set the meet‑or‑slice behaviour – here we keep the default “meet”
        // par.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET; // if needed

        // Show the resulting string representation
        Console.WriteLine("Align value : " + par.Align);          // numeric constant
        Console.WriteLine("String form: " + par.ToString());     // e.g. "xMaxYMid meet"
    }
}
