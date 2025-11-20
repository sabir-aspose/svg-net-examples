using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a <tspan> builder
        var tspan = new SVGTSpanElementBuilder()
            // Add a <script> element inside the <tspan>
            .AddScript(script => script
                // Set the MIME type of the script (optional but typical)
                .Type("text/javascript")
                // You could also set the script body here, e.g.:
                // .Content("console.log('Hello from tspan script');")
            );

        // For demonstration, attach the tspan to a simple SVG document
        var doc = new SVGDocumentBuilder()
            .AddRoot(root => root
                .AddGroup(g => g
                    .AddText(text => text
                        .AddTSpan(tspan)   // insert the configured tspan
                        .Content("Sample text")
                    )
                )
            )
            .Build();

        // Save the SVG (optional)
        doc.Save("output.svg");
    }
}
