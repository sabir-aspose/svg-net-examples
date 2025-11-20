using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new Document();

        // 2. Build a <filter> element that contains an <feComponentTransfer>
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("redBoost")                     // give the filter an id
            .AddChild(
                new SVGFEComponentTransferElementBuilder()
                    // 3. Configure the red‑channel transfer function (feFuncR)
                    .WithFeFuncR(feFuncR =>
                    {
                        // set the transfer function attributes
                        feFuncR.Attribute("type", "linear");
                        feFuncR.Attribute("slope", "2");   // double the red intensity
                    })
            );

        // 4. Append the filter to the <defs> section of the document
        doc.RootElement.AppendChild(filterBuilder.Build(doc));

        // 5. Create a simple rectangle that uses the filter
        var rectBuilder = new SVGRectElementBuilder()
            .X("10").Y("10").Width("180").Height("180")
            .Attribute("fill", "red")
            .Attribute("filter", "url(#redBoost)");

        doc.RootElement.AppendChild(rectBuilder.Build(doc));

        // 6. Save the SVG
        doc.Save("ComponentTransferExample.svg");
    }
}
