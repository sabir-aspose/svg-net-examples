using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new Document();

        // Build <feComponentTransfer> with an alpha‑channel function
        var componentTransferBuilder = new SVGFEComponentTransferElementBuilder()
            .WithFeFuncA(feFuncA =>
            {
                // Set the transfer function type and its parameters
                feFuncA.Attribute("type", "linear");   // possible values: identity, table, discrete, linear, gamma
                feFuncA.Attribute("slope", "0.5");    // example parameter for 'linear'
                feFuncA.Attribute("intercept", "0.2");
            });

        // Create the actual <feComponentTransfer> element inside the document
        SVGFEComponentTransferElement componentTransfer = componentTransferBuilder.Build(doc);

        // (Optional) put the filter into a <filter> element and attach it to the root
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(componentTransfer);
        doc.RootElement.AppendChild(filter);

        // Save the SVG
        doc.Save("ComponentTransferExample.svg");
    }
}
