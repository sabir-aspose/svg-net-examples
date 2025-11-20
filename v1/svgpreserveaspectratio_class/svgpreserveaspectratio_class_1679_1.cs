using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a new preserve‑aspect‑ratio object
        var preserve = new SVGPreserveAspectRatio();

        // Choose an alignment – here we use the constant for "xMidYMid"
        preserve.Align = (ushort)SVGPreserveAspectRatioConstants.SVG_PRESERVEASPECTRATIO_XMIDYMID;

        // Choose the scaling mode – "meet" means the whole viewBox fits inside the viewport
        preserve.MeetOrSlice = (ushort)SVGPreserveAspectRatioConstants.SVG_MEETORSLICE_MEET;

        // The object can now be assigned to any SVG element that supports the attribute
        // (e.g. an <svg> or <image> element). For this minimal demo we just print it.
        Console.WriteLine(preserve.ToString());   // Output: "xMidYMid meet"
    }
}
