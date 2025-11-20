using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class ConvolveMatrixDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter definition.
        var filter = new SVGFilterElementBuilder()
            .Id("convFilter")
            // <feConvolveMatrix> – 3×3 edge‑detect kernel
            .AddChild(
                new SVGFEConvolveMatrixElementBuilder()
                    .In("SourceGraphic")          // input image
                    .Result("convResult")         // name of the output
                    .KernelMatrix(                 // kernel values (row‑major)
                        -1, -1, -1,
                        -1,  8, -1,
                        -1, -1, -1)
                    .Bias(0)                       // optional bias
                    .TargetX(1)                    // centre of the 3×3 kernel
                    .TargetY(1)
                    .Build())
            .Build();

        // 3. Add the filter to the <defs> section.
        doc.RootElement.AppendChild(filter);

        // 4. Create a rectangle and reference the filter.
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#convFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG.
        doc.Save("ConvolveMatrixExample.svg");
    }
}
