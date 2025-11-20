using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SVGDocumentBuilder();

        // Add a <rect> element and set its attributes using fluent extensions
        docBuilder.AddRect(rect =>
        {
            rect.X(10)                // set x‑position
                .Y(20)                // <-- the Y extension you are looking for
                .Width(100)
                .Height(50)
                .Fill("red");
        });

        // Save the generated SVG
        docBuilder.Save("output.svg");
    }
}
