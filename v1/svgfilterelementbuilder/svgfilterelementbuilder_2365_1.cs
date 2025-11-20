using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builders and extension methods
using Aspose.Svg.Dom;              // SVGDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <filter> element (id = "myFilter")
        var filterBuilder = new SVGFilterElementBuilder()
            .AddFeFlood(floodColor: System.Drawing.Color.Red, result: "flood")
            .AddFeGaussianBlur(in: "flood", stdDeviation: 3, result: "blur");

        // 3. Append the built filter to <defs>
        var defs = doc.RootElement.AppendChild(new SVGDefsElement(doc));
        defs.AppendChild(filterBuilder.Build());

        // 4. Create a rectangle that uses the filter
        var rect = new SVGRectElement(doc)
        {
            X = 20, Y = 20, Width = 200, Height = 100,
            Fill = new SVGPaint("blue"),
            Filter = new SVGPaint("url(#myFilter)")
        };
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("filter_example.svg");
    }
}
