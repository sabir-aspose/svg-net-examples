using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // DOM interfaces (e.g., ISVGZoomAndPan)

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG file.
        var document = new SVGDocument("input.svg");

        // 2. The root <svg> element implements ISVGZoomAndPan.
        //    Cast it to the interface to access the ZoomAndPan property.
        if (document.RootElement is ISVGZoomAndPan zoomable)
        {
            // 3. Disable zooming and panning.
            zoomable.ZoomAndPan = (ushort)SVGZoomAndPan.SVG_ZOOMANDPAN_DISABLE;

            // 4. (Optional) Verify the change.
            Console.WriteLine($"ZoomAndPan set to: {zoomable.ZoomAndPan}");
        }

        // 5. Save the modified SVG.
        document.Save("output.svg");
    }
}
