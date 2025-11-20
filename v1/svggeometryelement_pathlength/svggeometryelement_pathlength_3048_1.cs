using System;
using Aspose.Svg;                     // core SVG classes
using Aspose.Svg.Dom;                 // SVGDocument, SVGGeometryElement, etc.
using Aspose.Svg.Builder;             // builder extensions (PathLength)

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a simple <path> element.
        //    The builder lets us describe the geometry fluently.
        var pathBuilder = doc.RootElement
            .CreatePath()
            .MoveTo(0, 0)          // M 0,0
            .LineTo(200, 0)        // L 200,0
            .LineTo(200, 100)      // L 200,100
            .ClosePath()           // Z
            .PathLength(300);      // <-- set the 'pathLength' attribute to 300

        // 3. Append the built element to the SVG root.
        doc.RootElement.AppendChild(pathBuilder.Element);

        // 4. Read back the pathLength value via SVGGeometryElement.PathLength.
        var geometry = (SVGGeometryElement)pathBuilder.Element;
        SVGAnimatedNumber animatedLength = geometry.PathLength;

        // The numeric value is stored in BaseVal (the non‑animated value).
        float length = animatedLength.BaseVal;   // BaseVal is part of SVGAnimatedNumber

        Console.WriteLine($"pathLength attribute = {length}");

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("output.svg");
    }
}
