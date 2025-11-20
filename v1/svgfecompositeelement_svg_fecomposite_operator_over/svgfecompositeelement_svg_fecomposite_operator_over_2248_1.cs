using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Add a simple rectangle that will be the source graphic
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "red");
        doc.RootElement.AppendChild(rect);

        // 3. Build a filter that contains an <feComposite> primitive
        var filterBuilder = new SVGFilterElementBuilder();
        var compositeBuilder = filterBuilder.FeComposite();

        // 4. Set the operator to “over” using the constant
        //    (the builder expects a CompositeOperator enum – the enum value
        //     that corresponds to “over” is the same as the constant above)
        compositeBuilder.Operator(
            (CompositeOperator)SVGFECompositeElement.SVG_FECOMPOSITE_OPERATOR_OVER);

        // 5. Finish the filter and attach it to the document
        var filter = filterBuilder.Build();
        doc.RootElement.AppendChild(filter);

        // 6. Apply the filter to the rectangle
        rect.SetAttribute("filter", $"url(#{filter.Id})");

        // 7. Save the result
        doc.Save("CompositeOver.svg");
    }
}
