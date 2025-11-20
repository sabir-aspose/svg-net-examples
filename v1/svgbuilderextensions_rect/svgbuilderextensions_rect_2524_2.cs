using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder – it implements ISVGElementBuilder & IRectAttributeSetter
        var docBuilder = new SVGDocumentBuilder();

        // Add a rectangle at (10,20) with size 150×80 pixels
        docBuilder
            .Rect(10, 20, 150, 80)          // sets x, y, width, height
            .Fill("steelblue")              // optional: set fill colour
            .Stroke("black")                // optional: set stroke colour
            .StrokeWidth(2);                // optional: set stroke width

        // Render the SVG to a file (the Save method is part of SVGDocumentBuilder)
        docBuilder.Save("example-rect.svg");
    }
}
