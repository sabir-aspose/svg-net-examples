using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <filter> element that will contain the <feTile>.
        var filterBuilder = doc.RootElement
                               .AddFilter()
                               .Id("myTileFilter")
                               .X(0).Y(0)               // optional position
                               .Width(200)               // <-- sets the filter's width attribute
                               .Height(200);             // optional height

        // 3. Inside the filter, add an <feTile> primitive.
        var feTileBuilder = filterBuilder
                            .AddFETile()
                            .X(0).Y(0)               // tile origin
                            .Width(200)               // <-- sets SVGFETileElement.Width
                            .Height(200);            // optional height

        // 4. Apply the filter to a simple rectangle so we can see the result.
        doc.RootElement
           .AddRect()
           .X(10).Y(10)
           .Width(180).Height(180)
           .Fill("lightblue")
           .Filter("url(#myTileFilter)");

        // 5. Save the SVG.
        doc.Save("FETileExample.svg");
        Console.WriteLine("SVG with <feTile> created.");
    }
}
