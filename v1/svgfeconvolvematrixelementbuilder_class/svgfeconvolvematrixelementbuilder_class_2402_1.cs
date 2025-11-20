using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty canvas)
        var doc = new SVGDocument();

        // 2. Build a simple 3×3 edge‑detect kernel
        var convolve = new SVGFEConvolveMatrixElementBuilder()
            .KernelMatrix(
                -1, -1, -1,
                -1,  8, -1,
                -1, -1, -1)      // kernel values
            .TargetX(1)            // centre of the 3×3 matrix
            .TargetY(1)
            .PreserveAlpha(true); // keep original alpha

        // 3. Create a <filter> element and add the primitive
        var filter = new SVGFilterElementBuilder()
            .Id("edgeFilter")
            .AddPrimitive(convolve)   // adds the <feConvolveMatrix>
            .Build();

        // 4. Append the filter definition to <defs>
        doc.RootElement.AppendChild(filter);

        // 5. Create a rectangle that will use the filter
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#edgeFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 6. Save the result
        doc.Save("ConvolveMatrixExample.svg");
    }
}
