using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder for an SVG document (the concrete builder type
        // implements ISVGElementBuilder & IStructuralElementBuilder).
        var docBuilder = new SVGDocumentBuilder();   // <-- concrete builder supplied by Aspose.SVG

        // Add the root <svg> element and configure it.
        docBuilder.AddSvg(svg =>
        {
            // Inside the configure action you can add child elements,
            // set attributes, etc.  Here we add a simple <rect> element.
            svg.AddRect(rect => 
            {
                // The rectangle builder provides attribute‑setter methods.
                // (Only the method signatures are shown – they are part of the
                //  Aspose.SVG builder API.)
                rect.X("20")
                    .Y("20")
                    .Width("160")
                    .Height("120")
                    .Fill("lightblue");
            });
        });

        // Build the SVG document and save it.
        SVGDocument document = docBuilder.Build();
        document.Save("output.svg");
    }
}
