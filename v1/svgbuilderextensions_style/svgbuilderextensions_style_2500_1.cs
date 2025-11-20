using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var svgDoc = new SVGDocument();

        // 2. Build the <svg> root element.
        svgDoc.RootElement()
            // Set an inline style on the root (optional).
            .Style("background:#f8f8f8;")
            // 3. Add a <rect> element and give it a style attribute.
            .AddRect(rect => rect
                .X(20).Y(30)               // position
                .Width(150).Height(80)     // size
                .Style("fill:#ff5722;stroke:#212121;stroke-width:3"))
            // 4. Save the file.
            .Save("styled_rectangle.svg");
    }
}
