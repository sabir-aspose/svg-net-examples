using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Builder.Attributes;   // contains the AlignmentBaseline enum

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var document = new SVGDocument();

        // 2. Obtain a document‑level builder.
        var docBuilder = new SVGDocumentBuilder(document);

        // 3. Add a <text> element and set its alignment‑baseline.
        docBuilder
            .AddText("Hello Aspose.SVG")          // creates a <text> element
            .X(20)                                // horizontal position
            .Y(40)                                // vertical position
            .AlignmentBaseline(AlignmentBaseline.Middle); // <-- the call we are demonstrating

        // 4. Save the result.
        document.Save("AlignmentBaselineExample.svg");
    }
}
