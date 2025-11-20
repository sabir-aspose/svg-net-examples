using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <script> element that loads an external file
        // and specifies a CORS policy of "anonymous".
        var scriptBuilder = new SVGScriptElementBuilder()
                                .Href("https://example.com/external.js")   // script source
                                .Type("text/javascript")                  // MIME type
                                .Crossorigin("anonymous");                // CORS setting

        // Append the built script element to the root <svg> element
        doc.RootElement.AppendChild(scriptBuilder.Build());

        // Save the SVG (optional – just to see the result)
        doc.Save("output.svg");
    }
}
