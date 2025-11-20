using System;
using Aspose.Svg;               // Core Aspose.SVG namespace
using Aspose.Svg.Dom;           // DOM classes (SVGDocument, SVGLinearGradientElement)

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <linearGradient id="myGradient"> element.
        var svgDoc = new SVGDocument("example.svg");

        // 2. Find the linearGradient element by its id.
        var gradient = svgDoc.GetElementById("myGradient") as SVGLinearGradientElement;
        if (gradient == null)
        {
            Console.WriteLine("Linear gradient with id 'myGradient' not found.");
            return;
        }

        // 3. Access the 'x1' attribute – it is exposed as an SVGAnimatedLength.
        //    The property itself is read‑only; you can query its type or further
        //    inspect the animated value if needed.
        var x1 = gradient.X1;
        Console.WriteLine($"The 'x1' attribute is of type: {x1.GetType().Name}");
    }
}
