using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a filter element that will hold the primitives
        var filterBuilder = new SVGFilterElementBuilder()
                               .Id("myFilter")
                               .X(0).Y(0).Width(1).Height(1);

        // 2. Build the <feDisplacementMap> primitive
        var displacementBuilder = new SVGFEDisplacementMapElementBuilder()
                                      .In2("SourceGraphic")   // second input
                                      .Scale(30);             // displacement factor

        // 3. Add the primitive to the filter
        filterBuilder.AddPrimitive(displacementBuilder);

        // 4. Create an SVG document and attach the filter to a rectangle
        var doc = new SVGDocument();
        doc.Root.AppendChild(filterBuilder.Build());

        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("url(#myFilter)")
                       .Build();
        doc.Root.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("DisplacementMap.svg");
    }
}
