using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty canvas)
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feConvolveMatrix primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter");                     // give the filter an id

        // 3. Configure the feConvolveMatrix element
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            .KernelMatrix( // 3×3 sharpening kernel
                0, -1, 0,
               -1, 5, -1,
                0, -1, 0)
            .TargetX(1)   // centre of the kernel in X (0‑based)
            .TargetY(1)   // centre of the kernel in Y (0‑based)
            .Divisor(1)   // optional – default is 1
            .Bias(0);     // optional – default is 0

        // 4. Add the primitive to the filter
        filterBuilder.AddPrimitive(convolveBuilder);

        // 5. Append the filter to the document’s <defs> section
        doc.RootElement.AppendChild(filterBuilder.Build());

        // 6. Create a rectangle that will use the filter
        var rectBuilder = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("orange")
            .Filter("url(#myFilter)");   // reference the filter

        doc.RootElement.AppendChild(rectBuilder.Build());

        // 7. Save the SVG
        doc.Save("ConvolveMatrixTargetY.svg");
    }
}
