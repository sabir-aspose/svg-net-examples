using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Build an SVG document that contains an inline script.
        var svg = new SVGSVGElementBuilder()
            .Width(300)                     // set canvas size (optional)
            .Height(200)
            .AddScript(script =>            // ← insert a <script> element
            {
                // Configure the script element.
                // The SVGScriptElementBuilder provides methods such as
                // Type(string), Href(string) and Content(string) – see its docs.
                script.Type("application/ecmascript");
                script.Content("alert('Hello from Aspose.SVG');");
            });

        // Render the built SVG to a file.
        // Build() creates the actual SVGDocument; Save writes it out.
        svg.Build().Save("example.svg");
    }
}
