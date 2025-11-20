using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;   // for the FilterInput enum

class Program
{
    static void Main()
    {
        // 1. Create a builder for the <feBlend> element.
        var blendBuilder = new SVGFEBlendElementBuilder()
            // 2. Specify the second input for the blend operation.
            //    Here we use the built‑in SourceGraphic input.
            .In2(FilterInput.SourceGraphic);

        // (Optional) If you need to set the first input as well,
        // you would use the corresponding In1 method on the builder
        // (not shown here because it is not part of the retrieved context).

        // 3. Add the blend primitive to a filter (illustrative – actual
        //    filter creation depends on the rest of your SVG building code).
        var filterBuilder = new SVGFilterElementBuilder()
            .AddChild(blendBuilder);   // AddChild is the typical way to nest primitives.

        // 4. Attach the filter to a document (simplified example).
        var doc = new SVGDocument();
        doc.RootElement.AppendChild(filterBuilder.Build());

        // Save the SVG (optional).
        doc.Save("output.svg");
    }
}
