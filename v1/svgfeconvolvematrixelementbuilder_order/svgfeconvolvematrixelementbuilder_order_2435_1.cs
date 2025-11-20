using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Create a filter element and add it to the <defs> section.
        var filter = new SVGFilterElementBuilder()
                         .Id("blurFilter")
                         .X(0).Y(0).Width(200).Height(200)
                         .Build();
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feConvolveMatrix> primitive.
        var convolve = new SVGFEConvolveMatrixElementBuilder()
                           // a 3×3 kernel (orderX = 3, orderY omitted → 3)
                           .Order(3)
                           // kernel values – simple edge‑enhancement matrix
                           .KernelMatrix(
                               0, -1, 0,
                              -1, 5, -1,
                               0, -1, 0)
                           // optional – centre of the kernel (default is 1,1)
                           .TargetX(1)
                           .TargetY(1)
                           .Build();

        // 4. Attach the primitive to the filter.
        filter.AppendChild(convolve);

        // 5. Apply the filter to a rectangle so we can see the effect.
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(180).Height(180)
                       .Fill("lightblue")
                       .Filter("url(#blurFilter)")
                       .Build();
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG.
        doc.Save("ConvolveMatrixExample.svg");
    }
}
