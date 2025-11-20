using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;   // contains the *Builder* classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        doc.RootElement.AppendChild(filter);

        // 3. Build a <feConvolveMatrix> primitive
        //    – a simple 3×3 edge‑detect kernel
        //    – set targetX = 1 (the centre column of the kernel)
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
                                  .KernelMatrix(
                                      0,  1, 0,
                                      1, -4, 1,
                                      0,  1, 0)   // kernel values
                                  .TargetX(1)               // X coordinate of the target pixel
                                  .TargetY(1);              // Y coordinate of the target pixel

        // 4. Append the built element to the filter
        //    (Build() returns an SVGFEConvolveMatrixElement)
        filter.AppendChild(convolveBuilder.Build());

        // 5. Read back the targetX value from the created element
        var convolve = (SVGFEConvolveMatrixElement)filter.FirstChild;
        int targetX = convolve.TargetX.BaseVal;   // SVGAnimatedInteger → int
        Console.WriteLine($"targetX = {targetX}");
    }
}
