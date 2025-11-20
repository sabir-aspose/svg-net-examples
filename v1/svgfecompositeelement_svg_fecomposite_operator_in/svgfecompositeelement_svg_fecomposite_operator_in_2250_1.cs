using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the primitives
        var filter = new SVGFilterElement(doc);
        filter.Id = "myFilter";
        doc.RootElement.AppendChild(filter);

        // 3. Build an <feComposite> primitive and set its operator to “in”
        var composite = new SVGFECompositeElementBuilder()
                            .Operator(CompositeOperator.In)               // ← uses the “in” operator
                            .Result("compositeResult")                    // optional – name of the output
                            .Build(doc);                                   // creates the element

        // 4. Add the primitive to the filter
        filter.AppendChild(composite);

        // 5. Apply the filter to a simple rectangle (just to demonstrate usage)
        var rect = new SVGRectElement(doc);
        rect.X = 10; rect.Y = 10; rect.Width = 100; rect.Height = 80;
        rect.Fill = new SVGPaint("red");
        rect.SetAttribute("filter", "url(#myFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG (or render it, etc.)
        doc.Save("CompositeInExample.svg");
    }
}
