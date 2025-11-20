using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var document = new SVGDocument();

        // 2. Get the root <svg> element (SVGSVGElement)
        SVGSVGElement root = document.RootElement;

        // 3. Enable zoom‑and‑pan (value = SVG_ZOOMANDPAN_MAGNIFY)
        //    The constants are defined on ISVGZoomAndPan.
        root.ZoomAndPan = ISVGZoomAndPan.SVG_ZOOMANDPAN_MAGNIFY;

        // 4. Add a simple shape so we can see something when the file is opened
        var circle = document.CreateElementNS(SVGDOMImplementation.SVG_NAMESPACE_URI, "circle") as SVGCircleElement;
        circle.SetAttribute("cx", "50");
        circle.SetAttribute("cy", "50");
        circle.SetAttribute("r",  "40");
        circle.SetAttribute("fill", "orange");
        root.AppendChild(circle);

        // 5. Save the SVG file
        document.Save("zoomAndPan-enabled.svg");
        Console.WriteLine("SVG saved – zoomAndPan is enabled.");
    }
}
