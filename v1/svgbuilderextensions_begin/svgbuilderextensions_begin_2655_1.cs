using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var docBuilder = new SvgDocumentBuilder();

        // Example: start building an <svg> element
        docBuilder
            .AddSvg(svg =>
            {
                // Suppose Begin sets the 'x' attribute of a <rect> element
                svg
                    .AddRect(rect => rect
                        .Begin("x", "10")          // <-- placeholder for the real Begin method
                        .Begin("y", "20")
                        .Width("100")
                        .Height("50")
                        .Fill("red"));
            });

        // Save the generated SVG
        docBuilder.Save("output.svg");
    }
}
