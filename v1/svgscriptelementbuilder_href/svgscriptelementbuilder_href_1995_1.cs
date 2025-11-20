using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains SVGScriptElementBuilder

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var document = new Document();

        // 2. Build a <script> element that references an external JS file
        var scriptBuilder = new SVGScriptElementBuilder()
                                .Href("https://example.com/myScript.js")   // <-- set external script URL
                                .Type("text/javascript");                 // optional: set MIME type

        // 3. Build the element and add it to the root <svg>
        var scriptElement = scriptBuilder.Build();
        document.Root.AppendChild(scriptElement);

        // 4. Save the SVG file
        document.Save("output.svg");
        Console.WriteLine("SVG with external script saved as output.svg");
    }
}
