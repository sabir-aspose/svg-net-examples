using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root.
        var filter = new SVGFilterElementBuilder()
                         .Id("myFilter")
                         .AddTo(doc.RootElement);   // Add the filter to the SVG

        // 3. Build an <feColorMatrix> primitive inside the filter.
        var feColorMatrix = new SVGFEColorMatrixElementBuilder()
                               .Type("matrix")                         // set the type attribute
                               .Values("1 0 0 0 0  0 1 0 0 0  0 0 1 0 0  0 0 0 1 0")
                               // 4. Attach a script to the <feColorMatrix> element.
                               .AddScript(script => script
                                   .Type("application/ecmascript")); // only the type attribute is shown

        // 5. Add the <feColorMatrix> element to the filter.
        feColorMatrix.AddTo(filter);

        // 6. Save the SVG (optional – just to see the result).
        doc.Save("output.svg");
    }
}
