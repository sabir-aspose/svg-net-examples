using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.DataTypes;   // for SVGPreserveAspectRatio constants

class Program
{
    static void Main()
    {
        // Load an existing SVG file
        var doc = new SVGDocument("input.svg");

        // The root <svg> element
        var svgRoot = doc.RootElement as SVGSVGElement;
        if (svgRoot == null)
        {
            Console.WriteLine("Root element is not <svg>.");
            return;
        }

        // Get the animated preserveAspectRatio object
        SVGAnimatedPreserveAspectRatio animatedPar = svgRoot.PreserveAspectRatio;

        // The static (base) value that holds the actual settings
        SVGPreserveAspectRatio par = animatedPar.BaseVal;

        // Show the current settings
        Console.WriteLine($"Align      : {par.Align}");
        Console.WriteLine($"MeetOrSlice: {par.MeetOrSlice}");

        // ---- Example change (optional) ----
        // Align the graphic to the top‑left corner and use the "slice" rule
        par.Align      = SVGPreserveAspectRatio.SVG_PRESERVEASPECTRATIO_XMINYMIN;
        par.MeetOrSlice = SVGPreserveAspectRatio.SVG_MEETORSLICE_SLICE;

        // Save the modified SVG
        doc.Save("output.svg");
        Console.WriteLine("Modified SVG saved as output.svg");
    }
}
