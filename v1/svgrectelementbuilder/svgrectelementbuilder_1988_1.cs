using System;
using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Builder;             // Contains SVGRectElementBuilder
using Aspose.Svg.Dom;                 // For SVGDocument (if you want to save)

class Program
{
    static void Main()
    {
        // 1. Create a rectangle builder
        var rectBuilder = new SVGRectElementBuilder()
                              .Rx(10, LengthType.Px)   // horizontal corner radius
                              .Ry(5, LengthType.Px);   // vertical corner radius

        // 2. (Optional) Add the rectangle to a document.
        //    The AddRect extension method is part of the builder API,
        //    but the exact overload is not shown in the extracted docs.
        //    Here we illustrate the typical pattern:
        var doc = new SVGDocument();                     // empty SVG document
        doc.RootElement.AppendChild(rectBuilder.Build()); // Build() creates the <rect>

        // 3. Save the SVG file (just to prove it works)
        doc.Save("rounded-rect.svg");
        Console.WriteLine("SVG file created.");
    }
}
