using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var svgDoc = new SVGDocument();

        // Build a filter that contains a feFuncB primitive
        svgDoc.Root
            .AddFilter(filter =>                     // <filter>
                filter.AddComponentTransfer(transfer => // <feComponentTransfer>
                    transfer.AddFuncB(funcB =>          // <feFuncB>
                        funcB.AddScript(script =>      // <script> inside <feFuncB>
                        {
                            // Example script configuration
                            script.SetAttribute("type", "application/ecmascript");
                            script.SetContent(
                                "function hello() { console.log('Hello from feFuncB script'); }");
                        }))))
            .AddRect(rect => rect
                .X(10).Y(10).Width(100).Height(100)
                .Fill("url(#myFilter)")); // apply the filter to a rectangle

        // Save the SVG (optional)
        svgDoc.Save("filter-with-script.svg");
    }
}
