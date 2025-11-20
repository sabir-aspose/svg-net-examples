using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SVGDocumentBuilder();

        // Add a <filter> element that contains an <feOffset> primitive
        docBuilder.AddFilter(filter =>
        {
            // Build the <feOffset> element
            filter.AddOffset(offset =>
            {
                // Attach a <script> element to the feOffset primitive
                offset.AddScript(script => script
                    .Type("text/javascript")          // set the MIME type
                    // you could also call .Href("myScript.js") or add inline code here
                );
            });
        });

        // Build the SVG document and save it
        var svgDocument = docBuilder.Build();
        svgDocument.Save("offset-with-script.svg");
    }
}
