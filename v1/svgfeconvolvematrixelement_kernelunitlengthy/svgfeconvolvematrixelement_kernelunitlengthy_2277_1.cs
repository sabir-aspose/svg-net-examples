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

        // 2. Build a <filter> element (required container for filter primitives)
        var filter = new SVGFilterElementBuilder()
                         .Id("myFilter")
                         .Build();

        // 3. Build the <feConvolveMatrix> primitive
        //    – set kernelUnitLength X = 2, Y = 3
        //    – supply a simple 3×3 sharpening kernel
        var convolve = new SVGFEConvolveMatrixElementBuilder()
                           .KernelUnitLength(2.0, 3.0)               // dx = 2, dy = 3
                           .KernelMatrix(0, -1, 0,
                                         -1, 5, -1,
                                          0, -1, 0)               // 3×3 matrix
                           .Build();

        // 4. Assemble the SVG tree
        filter.AppendChild(convolve);
        doc.RootElement.AppendChild(filter);

        // 5. Read the Y component of kernelUnitLength
        SVGAnimatedNumber yLength = convolve.KernelUnitLengthY;
        Console.WriteLine($"KernelUnitLengthY = {yLength.BaseVal}");

        // (optional) Save the SVG file
        doc.Save("output.svg");
    }
}
