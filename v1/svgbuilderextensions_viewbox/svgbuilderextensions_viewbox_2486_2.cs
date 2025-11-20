using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder
        var docBuilder = new SVGDocumentBuilder();

        // Configure the root <svg> element and set its viewBox
        docBuilder.Root()
                  .ViewBox(0, 0, 300, 150)   // ← sets viewBox="0 0 300 150"
                  .Width(300)                // optional – set explicit width
                  .Height(150);              // optional – set explicit height

        // Build the SVG document
        SVGDocument document = docBuilder.Build();

        // Save the result
        document.Save("output.svg");
    }
}
