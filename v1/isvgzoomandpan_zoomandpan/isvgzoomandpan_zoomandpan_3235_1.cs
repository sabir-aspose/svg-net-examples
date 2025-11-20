using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Dom;            // DOM interfaces

class Program
{
    static void Main()
    {
        // Load an SVG file (the root <svg> element implements ISVGZoomAndPan)
        var doc = new SVGDocument("input.svg");

        // Cast the root element to the zoom‑and‑pan interface
        if (doc.RootElement is ISVGZoomAndPan zoomable)
        {
            // Disable zooming and panning for this document
            zoomable.ZoomAndPan = SVGZoomAndPan.SVG_ZOOMANDPAN_DISABLE;

            // Or enable it:
            // zoomable.ZoomAndPan = SVGZoomAndPan.SVG_ZOOMANDPAN_MAGNIFY;
        }

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
