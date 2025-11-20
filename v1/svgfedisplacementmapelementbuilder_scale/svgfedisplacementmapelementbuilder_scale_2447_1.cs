using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder classes
using Aspose.Svg.Filters;          // filter element classes

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feDisplacementMap primitive
        var filterBuilder = new FilterBuilder()
            .Id("dispMap")                     // give the filter an id
            .Width(200).Height(200);           // optional size

        // 3. Add the feDisplacementMap element and set its attributes
        filterBuilder.FEDisplacementMap()
            .In1("SourceGraphic")               // the image to be displaced
            .In2("map")                         // the displacement map (defined later)
            .Scale(10)                          // <-- sets the ‘scale’ attribute
            .XChannelSelector("R")              // optional, which channel to use
            .YChannelSelector("G");             // optional

        // 4. Add a simple displacement map (a second image) to the filter
        filterBuilder.FEFlood()
            .Result("map")
            .FloodColor("lightblue");

        // 5. Attach the filter to the document root
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 6. Apply the filter to a rectangle so we can see the effect
        var rect = new SVGRectElement(doc);
        rect.X = new SVGLength(10);
        rect.Y = new SVGLength(10);
        rect.Width = new SVGLength(180);
        rect.Height = new SVGLength(180);
        rect.Fill = new SVGPaint("url(#dispMap)");   // use the filter
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("DisplacementMap.svg");
    }
}
