using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Dom;              // SVG DOM classes
using Aspose.Svg.Dom.Svg;          // filter‑related DOM classes
using Aspose.Svg.Dom.Svg.Filter;   // component‑transfer‑function enums

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build a <filter> element.
        var filter = doc.RootElement
                        .AddChild<SvgFilterElement>()          // <filter>
                        .SetAttribute("id", "myFilter");

        // 3. Inside the filter, add a <feComponentTransfer> element.
        var compTransfer = filter
                           .AddChild<SvgComponentTransferElement>(); // <feComponentTransfer>

        // 4. Add a red‑channel transfer function (<feFuncR>) and set its
        //    type to “gamma” and its exponent to 2.2.
        compTransfer
            .AddChild<SvgComponentTransferFunctionElement>()   // <feFuncR>
            .Type(ComponentTransferType.Gamma)                // sets type="gamma"
            .Exponent(2.2);                                   // sets exponent="2.2"

        // 5. Save the SVG so you can see the result.
        doc.Save("filter-with-exponent.svg");
    }
}
