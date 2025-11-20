using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the document
        var filter = (SVGFilterElement)doc.CreateElementNS(SVGNamespace.SVG, "filter");
        doc.RootElement.AppendChild(filter);

        // 3. Build an <feConvolveMatrix> primitive
        //    – 3 columns (orderX) and 5 rows (orderY)
        var convolve = new SVGFEConvolveMatrixElementBuilder()
                           .Order(3, 5)               // sets orderX = 3, orderY = 5
                           .Divisor(1)                // optional – required by the spec
                           .KernelMatrix(new[] { 0, -1, 0, -1, 5, -1, 0, -1, 0 }) // 3×3 example matrix
                           .Build(filter);

        // 4. Access the OrderY property (it is an SVGAnimatedInteger)
        SVGFEConvolveMatrixElement fe = (SVGFEConvolveMatrixElement)convolve;
        SVGAnimatedInteger orderY = fe.OrderY;

        // 5. Print the value – the animated integer exposes its base value through BaseVal
        Console.WriteLine($"orderY (rows in kernel) = {orderY.BaseVal}");
    }
}
