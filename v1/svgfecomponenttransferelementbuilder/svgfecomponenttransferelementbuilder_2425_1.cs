using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Builder;             // Builders for SVG elements
using Aspose.Svg.Filters;             // Filter‑primitive classes

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new Document();                     // empty SVG document

        // 2. Build the <feComponentTransfer> element.
        var componentTransferBuilder = new SVGFEComponentTransferElementBuilder()
                                           .Attribute("in", "SourceGraphic")   // input image
                                           .Attribute("result", "transfer"); // name of the output

        SVGFEComponentTransferElement componentTransfer =
            componentTransferBuilder.Build(doc);       // creates the element in the document

        // 3. (Optional) Add the element to a <filter> definition.
        //    Here we create a simple filter and attach the component‑transfer primitive.
        var filter = new SVGFilterElement(doc);
        filter.AppendChild(componentTransfer);         // add the primitive to the filter
        filter.SetAttribute("id", "myFilter");         // give the filter an id

        // 4. Append the filter to the SVG root so it becomes part of the document.
        doc.RootElement.AppendChild(filter);

        // 5. Save the SVG (for verification).
        doc.Save("ComponentTransferExample.svg");
    }
}
