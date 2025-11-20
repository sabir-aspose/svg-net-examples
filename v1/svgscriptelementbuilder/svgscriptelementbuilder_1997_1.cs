using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svgBuilder = new SVGSVGElementBuilder()
            .Width("200")
            .Height("200")
            // Add a <script> element as a child of <svg>
            .AddScript(script =>
                script.Type("text/javascript")               // <script type="text/javascript">
                      .Href("https://example.com/app.js")); // <script href="…">

        // Build the SVG DOM and save it
        using (var document = svgBuilder.Build())
        {
            document.Save("output.svg");
        }

        Console.WriteLine("SVG with script element created.");
    }
}
