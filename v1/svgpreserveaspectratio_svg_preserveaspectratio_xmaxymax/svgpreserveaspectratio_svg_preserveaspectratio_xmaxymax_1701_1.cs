using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Get the root <svg> element – it also has a preserveAspectRatio attribute
        var root = (SVGSVGElement)doc.RootElement;

        // Create a new SVGPreserveAspectRatio instance
        var ratio = new SVGPreserveAspectRatio();

        // Align to the bottom‑right corner (xMaxYMax) and use the default Meet behavior
        ratio.Align = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMAXYMAX;
        ratio.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_MEET; // optional, default

        // Apply the setting to the root element
        root.PreserveAspectRatio = ratio;

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
