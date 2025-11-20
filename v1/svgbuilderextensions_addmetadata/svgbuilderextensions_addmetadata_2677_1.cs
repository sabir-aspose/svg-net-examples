using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a document builder – the concrete type implements
        // ISVGElementBuilder and IStructuralElementBuilder.
        // (SVGDocumentBuilder is the typical entry point in Aspose.SVG.)
        var docBuilder = new SVGDocumentBuilder();

        // Build the SVG root element.
        docBuilder.AddSvg(svg =>
        {
            // Add a <metadata> element inside <svg>.
            svg.AddMetadata(metadata =>
            {
                // Put plain text inside the <metadata> element.
                metadata.AddContent("Created with Aspose.SVG – sample metadata");
            });

            // (Optional) add a simple rectangle so the file is not empty.
            svg.AddRect(rect =>
            {
                rect.X(10).Y(10).Width(100).Height(50).Fill("lightblue");
            });
        });

        // Save the generated SVG to a file.
        docBuilder.Save("sample-with-metadata.svg");
    }
}
