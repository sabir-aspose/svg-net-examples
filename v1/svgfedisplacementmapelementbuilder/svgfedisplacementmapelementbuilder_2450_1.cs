using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element (the container for filter primitives)
        var filter = new SVGFilterElement(doc);
        filter.Id = "dispMap";

        // 3. Build the <feDisplacementMap> primitive
        var dispMap = new SVGFEDisplacementMapElementBuilder()
                         .In2("SourceGraphic")          // second input
                         .Scale(30)                     // displacement intensity
                         .AddScript(sb =>               // optional script (demo)
                         {
                             sb.Content("console.log('displacement applied');");
                         })
                         .Build();                      // creates SVGFEDisplacementMapElement

        // 4. Add the primitive to the filter definition
        filter.AppendChild(dispMap);

        // 5. Add the filter to the document's <defs>
        doc.RootElement.AppendChild(filter);

        // 6. Create a rectangle and apply the filter
        var rect = new SVGRectElement(doc)
        {
            X = 10, Y = 10, Width = 200, Height = 100,
            Fill = new SVGPaint("orange")
        };
        rect.SetAttribute("filter", "url(#dispMap)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("DisplacementMap.svg");
    }
}
