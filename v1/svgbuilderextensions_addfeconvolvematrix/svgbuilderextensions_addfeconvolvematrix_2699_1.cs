using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root <svg>
        var filter = doc.Root
                        .AddFilter()
                        .Id("myFilter");               // give the filter an id

        // 3. Add <feConvolveMatrix> to the filter using the builder overload
        filter.AddFeConvolveMatrix(fe =>
        {
            // a 3×3 edge‑detect kernel
            fe.KernelMatrix(
                -1, -1, -1,
                -1,  8, -1,
                -1, -1, -1)
              .Bias(0)               // no bias
              .TargetX(1)            // centre of the kernel (X)
              .TargetY(1);           // centre of the kernel (Y)
        });

        // 4. Apply the filter to a simple rectangle
        doc.Root
           .AddRect()
           .X(10).Y(10).Width(180).Height(100)
           .Fill("lightblue")
           .Filter("url(#myFilter)");

        // 5. Save the SVG
        doc.Save("ConvolveMatrixExample.svg");
    }
}
