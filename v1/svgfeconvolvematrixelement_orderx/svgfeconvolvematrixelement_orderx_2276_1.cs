using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class ConvolveMatrixDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feConvolveMatrix primitive.
        var filter = new SVGFilterElementBuilder()
                         .Id("blurFilter")
                         .AddChild(
                             new SVGFEConvolveMatrixElementBuilder()
                                 .Order(5)                 // orderX = 5, orderY = 5 (default)
                                 .KernelMatrix("0 0 0 0 0 0 1 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0") // 5×5 identity‑like kernel
                                 .Result("output")
                         )
                         .Build();

        // 3. Append the filter to the document’s <defs>.
        doc.RootElement.AppendChild(filter);

        // 4. Retrieve the feConvolveMatrix element.
        var convolve = (SVGFEConvolveMatrixElement)filter.FirstElementChild;

        // 5. Read the animated OrderX value.
        int orderX = convolve.OrderX.BaseVal;   // BaseVal gives the current integer value
        Console.WriteLine($"orderX (kernel columns) = {orderX}");
    }
}
