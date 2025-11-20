using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a filter that modifies the green channel (feFuncG)
        var filter = doc.Root
            .AddFilter(filterBuilder =>               // <filter>
                filterBuilder
                    .AddComponentTransfer(ctBuilder => // <feComponentTransfer>
                        ctBuilder
                            .AddFuncG(funcGBuilder => // <feFuncG>
                                funcGBuilder
                                    .SetType(SVGComponentTransferFunctionType.Linear) // optional attribute
                                    .SetSlope(1.5)                                   // optional attribute
                                    .AddScript(scriptBuilder =>                     // <script>
                                    {
                                        // Example: inline JavaScript that logs a message
                                        scriptBuilder
                                            .SetType("application/ecmascript")
                                            .SetContent("console.log('feFuncG script executed');");
                                    })
                            )
                    )
            );

        // Save the SVG (optional – just to see the result)
        doc.Save("filter-with-script.svg");
    }
}
