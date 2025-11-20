using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder extensions
using Aspose.Svg.Dom;              // SVG DOM classes
using Aspose.Svg.Filters;         // filter‑related enums

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document
        var doc = new SVGDocument();

        // 2️⃣ Build a <filter> element
        var filter = doc.RootElement
                         .AddFilter()
                         .Id("myFilter");

        // 3️⃣ Inside the filter add a <feComponentTransfer> element
        var compTransfer = filter.AddComponentTransfer();

        // 4️⃣ Add a <feFuncR> (red channel) and set its type + tableValues
        compTransfer.AddFuncR()
                    .Type(ComponentTransferType.Table)          // set type attribute
                    .TableValues(0.0, 0.2, 0.5, 0.8, 1.0);      // ← our method

        // 5️⃣ Apply the filter to a rectangle so we can see the effect
        doc.RootElement
           .AddRect()
           .X(10).Y(10).Width(180).Height(80)
           .Fill("orange")
           .Filter("url(#myFilter)");

        // 6️⃣ Save the SVG
        doc.Save("filter-tableValues.svg");
    }
}
