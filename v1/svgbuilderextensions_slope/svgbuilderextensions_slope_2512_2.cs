using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // builder‑extension methods
using Aspose.Svg.Dom;              // SVGDocument, etc.

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build a filter that contains a component‑transfer function.
        svgDoc.RootElementBuilder()
            .AddFilter("myFilter", filter =>               // <filter id="myFilter">
                filter.AddComponentTransfer(transfer =>    //   <feComponentTransfer>
                    transfer.AddFuncR(func =>              //     <feFuncR>
                        func.Slope(2.0)                     //       slope="2"
                    )                                      //     </feFuncR>
                )                                          //   </feComponentTransfer>
            );                                             // </filter>

        // 3. Apply the filter to a simple rectangle so the SVG can be saved / viewed.
        svgDoc.RootElementBuilder()
            .AddRect(0, 0, 200, 100, rect => 
                rect.Style("fill:steelblue; filter:url(#myFilter)"));

        // 4. Save the SVG (optional – just to see the result).
        svgDoc.Save("filter-with-slope.svg");
        Console.WriteLine("SVG created.");
    }
}
