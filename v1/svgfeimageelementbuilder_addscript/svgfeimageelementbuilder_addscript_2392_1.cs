using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svg = new SVGDocumentBuilder()
            // Add a <filter> element
            .AddFilter(filter => filter
                // Add an <feImage> primitive inside the filter
                .AddFeImage(feImg => feImg
                    // Attach a <script> element to the <feImage>
                    .AddScript(script => script
                        // Example of configuring the script (attributes are optional)
                        .Type("application/ecmascript")
                        .Content("function onload(){ console.log('feImage script executed'); }")
                    )
                )
            );

        // Save the SVG to a file (optional – requires Aspose.Svg.Saving namespace)
        svg.Save("feImage-with-script.svg");
    }
}
