using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create the root <svg> element builder.
        var svgBuilder = new SVGSVGElementBuilder()
            // Add a <script> child element.
            .AddScript(script => script
                // Set the MIME type of the script.
                .Type("text/javascript")
                // (You could also set other generic attributes here, e.g. Id("myScript"))
            );

        // Build the SVG document.
        SVGDocument document = svgBuilder.Build();

        // Save the result.
        document.Save("example.svg");
    }
}
