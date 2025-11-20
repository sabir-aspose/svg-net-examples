using System;
using Aspose.Svg;                     // Core SVG types
using Aspose.Svg.Builder;             // Builder classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svgDoc = new SVGDocument();

        // 2. Build a <script> element
        var scriptBuilder = new SVGScriptElementBuilder()
                                .Type("text/javascript");   // set the MIME type

        // 3. Obtain the concrete SVGScriptElement instance
        SVGScriptElement scriptElement = scriptBuilder.Build();

        // 4. Set the script content (inner text of the element)
        scriptElement.TextContent = "console.log('Hello from SVG script!');";

        // 5. Append the script element to the root <svg> node
        svgDoc.RootElement.AppendChild(scriptElement);

        // 6. Save the SVG file
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG with script saved to output.svg");
    }
}
