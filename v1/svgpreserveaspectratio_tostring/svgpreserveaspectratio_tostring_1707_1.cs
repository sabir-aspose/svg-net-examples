using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a preserve‑aspect‑ratio instance.
        // The default is "xMidYMid meet".
        SVGPreserveAspectRatio ratio = new SVGPreserveAspectRatio();

        // Change the alignment and the meet‑or‑slice mode.
        // (Both members are part of the class – they are shown in the docs.)
        ratio.Align = SVGPreserveAspectRatio.SVG_ALIGN_XMIDYMIN;   // xMidYMin
        ratio.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_SLICE; // slice

        // Get the string that represents the current setting.
        string ratioString = ratio.ToString();

        Console.WriteLine("SVG preserveAspectRatio = " + ratioString);
        // Output: SVG preserveAspectRatio = xMidYMin slice
    }
}
