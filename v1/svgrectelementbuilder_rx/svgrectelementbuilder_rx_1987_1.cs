using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var svgDoc = new SVGDocument();

        // Build a <rect> element with rounded corners
        var rectBuilder = new SVGRectElementBuilder()
            .Rx(12)                     // horizontal radius = 12 px (default unit)
            .Ry(12)                     // optional – vertical radius, same value
            .Width(200)                 // width of the rectangle
            .Height(100)                // height of the rectangle
            .X(20)                      // x‑position
            .Y(30)                      // y‑position
            .Fill("lightblue");         // fill colour (example)

        // Append the built rectangle to the SVG root
        svgDoc.RootElement.AppendChild(rectBuilder.Build());

        // Save the SVG file
        svgDoc.Save("RoundedRect.svg");
    }
}
