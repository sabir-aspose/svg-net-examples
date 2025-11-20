using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // for SVGDocument, SVGGraphicsElement
using Aspose.Svg.Dom.Svg;      // for concrete element types

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new SVGDocument("sample.svg");

        // Find the first graphics element – e.g., a <rect> or <circle>
        SVGGraphicsElement graphics = doc.RootElement
                                          .GetElementsByTagName("rect")[0] as SVGGraphicsElement;

        // Access the RequiredFeatures list
        SVGStringList features = graphics.RequiredFeatures;

        // Print the values (if any)
        Console.WriteLine("requiredFeatures for the element:");
        foreach (string f in features)
        {
            Console.WriteLine($"  - {f}");
        }
    }
}
