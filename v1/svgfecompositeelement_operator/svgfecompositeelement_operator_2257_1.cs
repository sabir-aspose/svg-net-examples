using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Build a <filter> element that contains an <feComposite> primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter");                     // give the filter an id

        // 3. Build the <feComposite> element and set the operator to "over"
        var compositeBuilder = new SVGFECompositeElementBuilder()
            .Operator(CompositeOperator.Over)    // <-- sets the 'operator' attribute
            .In("SourceGraphic")                 // first input (default)
            .In2("BackgroundImage")              // second input
            .Result("compositeResult");          // name of the output of this primitive

        // 4. Add the primitive to the filter and the filter to the document
        filterBuilder.Add(compositeBuilder);
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 5. Create a rectangle that will use the filter
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("red")
            .Filter("url(#myFilter)")            // apply the filter
            .Build();

        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG (or render it, etc.)
        doc.Save("CompositeExample.svg");
    }
}
