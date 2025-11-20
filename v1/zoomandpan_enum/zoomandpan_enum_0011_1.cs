using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains the ZoomAndPan enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SvgDocument();

        // 2. Enable zooming/panning on the root <svg> element.
        //    The SVG attribute expects the string "magnify" or "disable".
        svgDoc.RootElement.SetAttribute(
            "zoomAndPan",
            ZoomAndPan.Magnify.ToString().ToLower()   // produces "magnify"
        );

        // 3. Save the result.
        svgDoc.Save("zoomAndPanExample.svg");
        Console.WriteLine("SVG saved with zoomAndPan = magnify");
    }
}
