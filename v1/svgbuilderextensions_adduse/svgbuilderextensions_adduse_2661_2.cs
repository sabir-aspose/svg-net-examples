using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder
        var docBuilder = new SVGDocumentBuilder();

        // Build the SVG structure
        docBuilder.AddSvg(svg =>
        {
            // Define a reusable circle inside <defs>
            svg.AddDefs(defs => defs.AddCircle(circle =>
            {
                circle.Id("myCircle")          // give it an id so it can be referenced
                      .Cx(50).Cy(50).R(30)      // position and radius
                      .Fill("steelblue");       // colour
            }));

            // Insert a <use> element that references the circle defined above
            svg.AddUse(use =>
            {
                use.Href("#myCircle")          // reference the element by its id
                   .X(10).Y(20)                // place the copy at (10,20)
                   .Fill("orange");           // optional – override fill colour
            });
        });

        // Build the SVG document and save it
        SVGDocument doc = docBuilder.Build();
        doc.Save("output.svg");
    }
}
