using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // Find the first graphics element – e.g. a <rect> or <circle>
        // (All drawable elements derive from SVGGraphicsElement)
        SVGGraphicsElement graphics = doc.RootElement
                                          .GetElementsByTagName("rect")[0] as SVGGraphicsElement;

        if (graphics == null)
        {
            Console.WriteLine("No <rect> element found.");
            return;
        }

        // Get the nearest viewport element (the closest ancestor <svg>)
        SVGElement nearestViewport = graphics.NearestViewportElement;

        if (nearestViewport != null)
        {
            // The viewport is itself an <svg> element – print its id (if any)
            string viewportId = nearestViewport.GetAttribute("id");
            Console.WriteLine($"Nearest viewport element is <svg> with id: {viewportId}");
        }
        else
        {
            Console.WriteLine("The element is the outermost <svg>; no nearest viewport.");
        }
    }
}
