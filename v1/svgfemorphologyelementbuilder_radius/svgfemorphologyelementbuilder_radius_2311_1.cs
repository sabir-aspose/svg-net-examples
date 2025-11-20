using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Define a filter that will dilate the graphic.
        var filter = new SVGFilterElementBuilder()
                         .Id("morphFilter")
                         .AddFEMorphology()
                             .Operator(MorphologyOperator.Dilate)   // set operation
                             .Radius(5)                             // rx = 5, ry = 5 (default)
                         .Parent()                                 // go back to filter builder
                     .Build();

        // 3. Append the filter definition to <defs>.
        doc.RootElement.AppendChild(filter);

        // 4. Create a simple rectangle and apply the filter.
        var rect = new SVGRectElementBuilder()
                       .X(20).Y(20)
                       .Width(100).Height(80)
                       .Fill("steelblue")
                       .Filter("url(#morphFilter)")
                   .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG.
        doc.Save("MorphologyExample.svg");
    }
}
