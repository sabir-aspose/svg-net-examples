using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build an <feComposite> element and set its operator.
        var compositeBuilder = new SVGFECompositeElementBuilder()
                                   .Operator(CompositeOperator.Over);   // ← set the operator

        // 3. Add the built element to the <defs> section of the SVG.
        // (The Build() method creates the actual SVGFECompositeElement instance.)
        var defs = svgDoc.RootElement.Defs;               // get/create <defs>
        defs.AppendChild(compositeBuilder.Build());

        // 4. Save the SVG (optional – just to see the result).
        svgDoc.Save("composite_example.svg");
    }
}
