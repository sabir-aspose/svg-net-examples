using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains a feConvolveMatrix primitive
        var filter = new SVGFilterElementBuilder()
            .Id("blurFilter")
            .Add(
                new SVGFEConvolveMatrixElementBuilder()
                    .KernelMatrix( // a simple 3×3 edge‑detect kernel
                        0, -1, 0,
                        -1, 4, -1,
                        0, -1, 0)
                    .Bias(0.2)            // <-- set the bias
                    .Divisor(1)           // optional, default is 1
                    .TargetX(1)           // centre of the kernel
                    .TargetY(1));

        // 3. Append the filter definition to <defs>
        var defs = new SVGDefsElementBuilder().Add(filter).Build();
        doc.RootElement.AppendChild(defs);

        // 4. Create a rectangle that uses the filter
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(200).Height(100)
            .Fill("steelblue")
            .Filter("url(#blurFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("ConvolveMatrixWithBias.svg");
    }
}
