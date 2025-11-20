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

        // 2. Define a filter that will contain the feConvolveMatrix primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("sharpenFilter")
            .X(-0.2).Y(-0.2).Width(1.4).Height(1.4);   // enlarge the filter region a little

        // 3. Build the feConvolveMatrix element
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            // a 3×3 sharpening kernel:  0 -1  0
            //                         -1  5 -1
            //                          0 -1  0
            .KernelMatrix(
                0, -1, 0,
               -1,  5, -1,
                0, -1, 0)
            .Divisor(1)          // optional – sum of kernel values (default = 1)
            .Bias(0)             // optional – no bias
            .TargetX(1)          // centre of the 3×3 kernel
            .TargetY(1);

        // 4. Add the primitive to the filter
        filterBuilder.AddPrimitive(convolveBuilder);

        // 5. Append the filter to the <defs> section of the document
        doc.RootElement.Defs.AppendChild(filterBuilder.Build());

        // 6. Create a rectangle that uses the filter
        var rect = new SVGRectElementBuilder()
            .X(20).Y(20).Width(200).Height(150)
            .Fill("orange")
            .Filter("url(#sharpenFilter)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("ConvolveMatrixExample.svg");
    }
}
