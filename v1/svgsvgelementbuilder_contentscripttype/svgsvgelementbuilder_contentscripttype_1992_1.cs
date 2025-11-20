using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for the root <svg> element
        var svgBuilder = new SVGSVGElementBuilder()
            .Width("200")                     // optional size attributes
            .Height("200")
            .ContentScriptType("text/ecmascript"); // ← set the default script type

        // Add a simple script element (the script itself is optional for the demo)
        svgBuilder.AddScript(script =>
        {
            script.Type("text/ecmascript")   // explicit type – not required because of ContentScriptType
                  .Content(new StringContent("console.log('Hello SVG');"));
        });

        // Build the SVG document
        using (var document = svgBuilder.Build())
        {
            // Save to a file (or stream) – just to see the result
            document.Save("output.svg");
        }

        Console.WriteLine("SVG created with contentScriptType=\"text/ecmascript\".");
    }
}
