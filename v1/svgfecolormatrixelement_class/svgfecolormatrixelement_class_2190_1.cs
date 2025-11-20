using Aspose.Svg;
using Aspose.Svg.Filters;          // SVGFEColorMatrixElement
using Aspose.Svg.Builder;          // SVGFEColorMatrixElementBuilder
using Aspose.Svg.Builder.Enums;   // ColorMatrixOperation

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feColorMatrix> that converts colours to grayscale.
        var feBuilder = new SVGFEColorMatrixElementBuilder()
            .TypeAndValues(
                ColorMatrixOperation.Matrix,               // type = "matrix"
                // 5×4 matrix values (R,G,B,A,offset) – grayscale conversion
                0.33, 0.33, 0.33, 0, 0,
                0.33, 0.33, 0.33, 0, 0,
                0.33, 0.33, 0.33, 0, 0,
                0,    0,    0,    1, 0);

        // 3. Build the element inside the document.
        SVGFEColorMatrixElement fe = (SVGFEColorMatrixElement)feBuilder.Build(doc);

        // 4. (Optional) Inspect the Type property – it reflects the chosen enum.
        var typeEnum = fe.Type.BaseVal;   // SVGAnimatedEnumeration.BaseVal returns the enum value

        // 5. Add the element to the SVG root (or to a <filter> you create separately).
        doc.RootElement.AppendChild(fe);

        // 6. Save the SVG (shows the grayscale filter ready to be referenced).
        doc.Save("grayscale.svg");
    }
}
