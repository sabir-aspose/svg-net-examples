using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods
using Aspose.Svg.Filters;          // filter element classes

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ Add a <filter> element to the root <svg>
        var filter = (SVGFilterElement)doc.RootElement.AppendChild(
                         new SVGFilterElement(doc));

        // 3️⃣ Inside the filter add <feComponentTransfer>
        var compTransfer = (SVGFEComponentTransferElement)filter.AppendChild(
                               new SVGFEComponentTransferElement(doc));

        // 4️⃣ Build the <feFuncR> element using the builder extensions
        //    (the builder returned by AppendChild implements the required interfaces)
        var feFuncRBuilder = (SVGFEFuncRElement)compTransfer.AppendChild(
                                 new SVGFEFuncRElement(doc));

        // 5️⃣ Set the transfer‑function attributes
        feFuncRBuilder
            .Amplitude(0.5)                     // <-- our method of interest
            .Exponent(2.0)                      // another builder extension
            .Type(ComponentTransferType.Linear); // yet another extension

        // 6️⃣ Save the SVG (optional – just to see the result)
        doc.Save("filter-with-amplitude.svg");
    }
}
