using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains an <feMorphology> primitive.
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("morphFilter")
            .AddPrimitive(
                new SVGFEMorphologyElementBuilder()
                    .Operator(MorphologyOperator.Dilate)   // dilate = "dilate"
                    .RadiusX(5)                            // horizontal radius
                    .RadiusY(5)                            // vertical radius
                    .In1("SourceGraphic")                  // input image
                    .Result("morphed")                     // name of the output
            );

        // 3. Append the filter to the <defs> section of the document.
        doc.RootElement.Definitions.AppendChild(filterBuilder.Build());

        // 4. (Optional) Apply the filter to a rectangle so we can see the effect.
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#morphFilter)")
            .Build();
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG.
        doc.Save("MorphologyExample.svg");
    }
}
