using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder
        var docBuilder = new SVGDocumentBuilder();

        // Add a <defs> section and a radial gradient named "myGrad"
        docBuilder.Root
            .AddDefs()
                .AddRadialGradient("myGrad", radial =>
                {
                    // Insert a <script> element into the radialGradient
                    radial.AddScript(script => script.Type("text/javascript"));
                });

        // Build the SVG document and save it
        var svgDocument = docBuilder.Build();
        svgDocument.Save("radialGradientWithScript.svg");
    }
}
