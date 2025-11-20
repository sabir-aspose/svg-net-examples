using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document builder
        var svgBuilder = new SVGDocumentBuilder();

        // Add the root <svg> element
        svgBuilder.AddSvg(svg =>
        {
            // Add a <g> group inside the SVG
            svg.AddG(g =>
            {
                // (If AddA existed, you would add it here)
                // g.AddA(a => a
                //        .Href("https://example.com")
                //        .AddRect(r => r.Width(100).Height(50).Fill("blue")));
            });
        });

        // Save the SVG to a file
        svgBuilder.Save("output.svg");
    }
}
