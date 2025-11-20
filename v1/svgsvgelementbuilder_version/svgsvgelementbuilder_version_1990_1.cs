using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        Document doc = new Document();

        // Build the root <svg> element and set its version attribute to 1.1
        SVGSVGElementBuilder builder = new SVGSVGElementBuilder()
                                           .Version(1.1);   // ← sets version="1.1"

        // Build the element inside the document
        SVGSVGElement svgRoot = builder.Build(doc);

        // Attach the built element as the document root
        doc.Root = svgRoot;

        // Save the SVG file
        doc.Save("output.svg");
    }
}
