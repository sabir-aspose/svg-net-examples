using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Define a filter element
        var filter = doc.CreateElement<SVGFilterElement>();
        filter.Id = "myFilter";
        doc.RootElement.AppendChild(filter);

        // 3. Add an <feTile> primitive and give it a result name "tiled"
        filter
            .AddFilterPrimitive<SVGFETileElement>()          // creates <feTile>
            .Result("tiled")                                 // sets result="tiled"
            .In1("SourceGraphic")                            // optional: input source
            .Width(200)                                      // optional: width of the tile
            .Height(200);                                    // optional: height of the tile

        // 4. Use the result of the tile in a subsequent primitive, e.g. <feOffset>
        filter
            .AddFilterPrimitive<SVGFEOffsetElement>()
            .In1("tiled")                                    // reads the output of <feTile>
            .Result("offsetted")
            .DX(10).DY(10);

        // 5. Apply the filter to a rectangle so we can see the effect
        var rect = doc.CreateElement<SVGRectElement>();
        rect.X = 0; rect.Y = 0; rect.Width = 200; rect.Height = 200;
        rect.Fill = new SVGPaint("red");
        rect.SetAttribute("filter", "url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("ResultExample.svg");
    }
}
