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

        // 3. Create a new SVGPreserveAspectRatio instance
        var par = new SVGPreserveAspectRatio
        {
            // Align to the top‑right corner (xMaxYMin)
            Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMAXYMIN,

            // Keep the aspect ratio by meeting the viewport (default behaviour)
            MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET
        };

        // 4. Apply the preserveAspectRatio setting to the root element
        root.PreserveAspectRatio = par;

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
