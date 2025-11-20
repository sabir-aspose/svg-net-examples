using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load a simple SVG (or create a new one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // Create a filter element
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        filter.SetAttribute("id", "dispMap");
        root.AppendChild(filter);

        // Create <feDisplacementMap> primitive
        var disp = (SVGFEDisplacementMapElement)doc.CreateElementNS(SVGNamespace.SVG, "feDisplacementMap");
        disp.In1.BaseVal = "SourceGraphic";
        disp.In2.BaseVal = "SourceAlpha";
        disp.XChannelSelector.BaseVal = SVGFEDisplacementMapElement.SVG_CHANNEL_R; // valid selector
        disp.YChannelSelector.BaseVal = SVGFEDisplacementMapElement.SVG_CHANNEL_G; // valid selector

        // Demonstrate the UNKNOWN constant – it is the default when the selector cannot be parsed
        if (disp.XChannelSelector.BaseVal == SVGFEDisplacementMapElement.SVG_CHANNEL_UNKNOWN)
            Console.WriteLine("X channel selector is unknown (invalid SVG).");

        filter.AppendChild(disp);

        // Save the SVG (optional)
        doc.Save("output.svg");
    }
}
