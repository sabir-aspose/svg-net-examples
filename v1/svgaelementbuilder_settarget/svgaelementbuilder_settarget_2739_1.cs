using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty root <svg> element)
        var svgDoc = new SvgDocument();

        // 2. Build an <a> element and set its target attribute
        var aBuilder = new SVGAElementBuilder()
                           .SetTarget("_blank");   // open linked resource in a new window/tab

        // 3. Build the actual element (the Build method is part of the builder pattern)
        var aElement = aBuilder.Build();

        // 4. (Optional) Add a child element that will be the clickable content,
        //    e.g., a simple rectangle.
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(100).Height(50)
                       .Fill("steelblue")
                       .Build();

        aElement.AppendChild(rect);
        svgDoc.RootElement.AppendChild(aElement);

        // 5. Save the SVG file
        svgDoc.Save("anchor_with_target.svg");
        Console.WriteLine("SVG saved.");
    }
}
