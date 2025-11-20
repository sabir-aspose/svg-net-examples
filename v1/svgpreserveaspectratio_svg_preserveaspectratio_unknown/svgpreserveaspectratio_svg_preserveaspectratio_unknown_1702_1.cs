using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Create a fresh SVGPreserveAspectRatio instance
        var preserve = new SVGPreserveAspectRatio();

        // Force the Align field to the sentinel value “unknown”
        preserve.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_UNKNOWN;

        // (Optional) also set the MeetOrSlice field to its unknown sentinel
        preserve.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_UNKNOWN;

        // Show the current state – ToString() returns a string representation
        Console.WriteLine("Align  : " + preserve.Align);          // 0 (unknown)
        Console.WriteLine("MeetOrSlice : " + preserve.MeetOrSlice);
        Console.WriteLine("Full string : " + preserve.ToString());

        // Typical usage: check whether the value is known before applying it
        if (preserve.Align == SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_UNKNOWN)
        {
            Console.WriteLine("The preserveAspectRatio alignment is unknown – use a default.");
            // e.g. set a safe default
            preserve.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMIDYMID;
        }

        // At this point the object holds a valid alignment that can be assigned
        // to an SVG element (e.g., svgRoot.PreserveAspectRatio = preserve);
    }
}
