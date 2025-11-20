using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        using var document = new SVGDocument();

        // 2. Build a <filter> that contains an <feBlend> primitive.
        var filterBuilder = new SVGFilterElementBuilder()
            .AddFEBlend(feBlend => 
                feBlend
                    // 3. Attach a <script> element to the <feBlend>.
                    .AddScript(script =>
                    {
                        // Example: inline JavaScript that logs a message.
                        script
                            .SetAttribute("type", "application/ecmascript")
                            .SetContent("console.log('feBlend script executed');");
                    })
                    // (optional) set other feBlend attributes here
                    .SetAttribute("mode", "multiply")
                    .SetAttribute("in", "SourceGraphic")
                    .SetAttribute("in2", "BackgroundImage")
            );

        // 4. Append the filter to the document’s <defs>.
        document.RootElement
                .AddChild(new SVGDefsElementBuilder())
                .AddChild(filterBuilder);

        // 5. Save the SVG (for demonstration – normally you would write to a file/stream).
        document.Save("BlendWithScript.svg");
    }
}
