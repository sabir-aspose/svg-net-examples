using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;          // builders for filter primitives
using Aspose.Svg.Filters;         // SVGFilterElement

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Add a <filter> element to the root
        var filter = new SVGFilterElement(doc);
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feComponentTransfer> primitive
        var compTransferBuilder = new SVGFEComponentTransferElementBuilder()
                                      .Attribute("in", "SourceGraphic"); // filter‑primitive‑in attribute

        SVGFEComponentTransferElement compTransfer = compTransferBuilder.Build(doc);

        // 4. Create a simple <feFuncR> child (linear transfer, 50 % slope)
        var funcRBuilder = new SVGFEFuncRElementBuilder()
                               .Attribute("type", "linear")
                               .Attribute("slope", "0.5");

        var funcR = funcRBuilder.Build(doc);
        compTransfer.AppendChild(funcR);   // attach the child to the component‑transfer element

        // 5. Add the completed primitive to the filter
        filter.AppendChild(compTransfer);

        // 6. Save the SVG (optional)
        doc.Save("ComponentTransferExample.svg");
    }
}
