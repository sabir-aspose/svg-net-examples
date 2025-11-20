using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <script> element that references an external file.
        var scriptBuilder = new SVGScriptElementBuilder()
                                .Href("https://example.com/external.js")   // script source
                                .Type("text/javascript")                  // MIME type
                                .Crossorigin("anonymous");                // CORS setting

        // 3. Append the script element to the root <svg>.
        doc.RootElement.AppendChild(scriptBuilder.Build());

        // 4. (Optional) Access the property directly after creation.
        var scriptElem = (SVGScriptElement)doc.RootElement.LastChild;
        Console.WriteLine($"CrossOrigin attribute = {scriptElem.CrossOrigin}");

        // 5. Save the SVG.
        doc.Save("output.svg");
    }
}
