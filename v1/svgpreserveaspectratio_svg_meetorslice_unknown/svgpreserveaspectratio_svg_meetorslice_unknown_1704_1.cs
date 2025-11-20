using System;
using Aspose.Svg.DataTypes;          // SVGPreserveAspectRatio lives here

class Program
{
    static void Main()
    {
        // Create a new SVGPreserveAspectRatio instance.
        // (In real code you would obtain it from an SvgDocument or an element,
        //  but the class can be instantiated directly for the demo.)
        SVGPreserveAspectRatio ratio = new SVGPreserveAspectRatio();

        // Set a valid value – “meet”.
        ratio.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;
        Console.WriteLine($"Valid value: {ratio.MeetOrSlice} ({ratio})");

        // ------------------------------------------------------------
        // Simulate reading an unknown value.
        // (Assigning UNKNOWN is technically invalid, but we do it only
        //  to show how the constant is used for detection.)
        // ------------------------------------------------------------
        ratio.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_UNKNOWN;

        // Detect the unknown state.
        if (ratio.MeetOrSlice == SVGPreserveAspectRatio.SVG_MEETORSLICE_UNKNOWN)
        {
            Console.WriteLine("The preserveAspectRatio meet-or-slice value is UNKNOWN – " +
                              "the SVG source contains an unsupported value.");
        }
        else
        {
            Console.WriteLine($"MeetOrSlice = {ratio.MeetOrSlice}");
        }
    }
}
