using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a builder for the <feMorphology> element.
        var morphologyBuilder = new SVGFEMorphologyElementBuilder()
                                   // 2. Set the operation – here we use "erode".
                                   .Operator(MorphologyOperator.Erode)
                                   // 3. Define the radius (4 units on both axes).
                                   .Radius(4);

        // The builder now holds a configured SVGFEMorphologyElement.
        // You can add it to a filter definition, e.g.:
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("myMorphFilter")
                                .AddChild(morphologyBuilder);   // Add the <feMorphology> primitive

        // Create a document and attach the filter.
        var doc = new SVGDocument();
        doc.RootElement.AppendChild(filterBuilder.Build());

        // Save the SVG (the filter can be referenced later with filter="url(#myMorphFilter)").
        doc.Save("MorphologyExample.svg");
    }
}
