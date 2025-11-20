using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file
        var doc = new SVGDocument("sample.svg");

        // The root <svg> element implements SVGGraphicsElement
        var graphicsRoot = doc.RootElement as SVGGraphicsElement;
        if (graphicsRoot == null)
        {
            Console.WriteLine("Root element is not a graphics element.");
            return;
        }

        // Get the tight bounding box of the root (or any other graphics element)
        SVGRect bbox = graphicsRoot.GetBBox();

        // Output the box values (SVGRect typically exposes X, Y, Width, Height)
        Console.WriteLine($"BBox: X={bbox.X}, Y={bbox.Y}, " +
                          $"Width={bbox.Width}, Height={bbox.Height}");
    }
}
