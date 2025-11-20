using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder
        var docBuilder = new SVGDocumentBuilder();

        // Build a <textPath> element and add a <tspan> inside it
        docBuilder.AddTextPath(textPath =>
        {
            // Point the textPath to a previously defined <path> (id="myPath")
            textPath.Href("#myPath");

            // Add a <tspan> to the <textPath>
            textPath.AddTSpan(tspan =>
            {
                // ---- configure the tspan here ----
                // Example: set the displayed text (method exists on SVGTSpanElementBuilder)
                tspan.AddText("Hello, Aspose.SVG!");

                // Example: give the tspan a red fill colour
                tspan.AddStyle(style => style.Fill("red"));
            });
        });

        // Finish the document and save it
        var svgDocument = docBuilder.Build();
        svgDocument.Save("output.svg");
    }
}
