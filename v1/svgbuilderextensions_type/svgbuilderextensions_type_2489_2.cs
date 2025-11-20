using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Enums;          // contains ComponentTransferType

class Program
{
    static void Main()
    {
        // 1️⃣ Create an empty SVG document.
        using var document = new SVGDocument();

        // 2️⃣ Build the <filter> element.
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")                     // give the filter an id
            .AddComponentTransfer(ctBuilder =>    // <feComponentTransfer>
                ctBuilder
                    // 3️⃣ Add a function for the red channel and set its type to Linear.
                    .AddFuncR(funcR => funcR
                        .Type(ComponentTransferType.Linear)   // ← the API we are demonstrating
                        .Slope(1.5f))                         // example attribute for Linear
            );

        // 4️⃣ Append the filter to the document’s <defs>.
        document.RootElement.AddChild(filterBuilder.Build());

        // 5️⃣ Use the filter on a simple rectangle.
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(180).Height(80)
            .Fill("orange")
            .Filter("url(#myFilter)");
        document.RootElement.AddChild(rect.Build());

        // 6️⃣ Save the SVG.
        document.Save("output.svg");
        Console.WriteLine("SVG with component‑transfer filter saved as output.svg");
    }
}
