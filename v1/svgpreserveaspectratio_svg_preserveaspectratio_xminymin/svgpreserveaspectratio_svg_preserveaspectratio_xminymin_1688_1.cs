using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGPreserveAspectRatio

class Program
{
    static void Main()
    {
        // 1. Create a new SVGPreserveAspectRatio instance
        var preserve = new SVGPreserveAspectRatio();

        // 2. Align the content to the top‑left corner (xMinYMin)
        preserve.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMINYMIN;

        // 3. (Optional) you can also set MeetOrSlice if needed.
        // preserve.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;

        // 4. Show the resulting value
        Console.WriteLine("Align value: " + preserve.Align);          // prints the ushort constant
        Console.WriteLine("String form: " + preserve.ToString());    // uses SVGPreserveAspectRatio.ToString()
    }
}
