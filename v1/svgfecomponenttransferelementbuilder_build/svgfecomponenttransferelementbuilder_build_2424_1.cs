using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();                     // empty SVG document

        // 2. Create a builder for the feComponentTransfer element.
        var transferBuilder = new SVGFEComponentTransferElementBuilder();

        // 3. (Optional) set any attributes you need on the element.
        //    The generic Attribute method is guaranteed to exist.
        transferBuilder.Attribute("in", "SourceGraphic");   // input of the filter
        transferBuilder.Attribute("result", "transferOut"); // name of the output

        // 4. Build the element inside the document.
        SVGFEComponentTransferElement transferElement = transferBuilder.Build(doc);

        // 5. Add the element to a <filter> (or directly to the root if you prefer).
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(transferElement);
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG (optional – just to see the result).
        doc.Save("ComponentTransfer.svg");
    }
}
