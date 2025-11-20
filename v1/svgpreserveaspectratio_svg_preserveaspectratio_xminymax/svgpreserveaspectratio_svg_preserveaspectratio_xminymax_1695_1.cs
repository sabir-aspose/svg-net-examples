using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.DataTypes;          // contains SVGPreserveAspectRatio

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Get the root <svg> element – it implements the preserveAspectRatio attribute
        var root = doc.RootElement as SVGSVGElement;

        // 3. Create a new SVGPreserveAspectRatio object
        var par = new SVGPreserveAspectRatio();

        // 4. Set the alignment to xMinYMax
        par.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMINYMAX;

        // (optional) keep the default meet-or-slice behaviour (meet)
        // par.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET;

        // 5. Apply the preserveAspectRatio setting to the root element
        root.PreserveAspectRatio = par;

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
