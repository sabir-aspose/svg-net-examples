using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGPreserveAspectRatio

class Program
{
    static void Main()
    {
        // Create a new SVGPreserveAspectRatio instance
        var preserve = new SVGPreserveAspectRatio();

        // 1️⃣ Set the alignment to “none” – aspect ratio will not be preserved
        preserve.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_NONE;

        // 2️⃣ (optional) set the meet‑or‑slice mode; here we keep the default “meet”
        preserve.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;

        // Show the resulting string representation (for debugging / logging)
        Console.WriteLine("PreserveAspectRatio = " + preserve.ToString());

        // -----------------------------------------------------------------
        // Typical usage: assign the object to an element that supports the
        // preserveAspectRatio attribute (e.g., <svg>, <image>, <foreignObject>).
        // The following line is illustrative – the exact property name may
        // differ depending on the element type, but the idea is the same:
        // element.PreserveAspectRatio = preserve;
        // -----------------------------------------------------------------
    }
}
