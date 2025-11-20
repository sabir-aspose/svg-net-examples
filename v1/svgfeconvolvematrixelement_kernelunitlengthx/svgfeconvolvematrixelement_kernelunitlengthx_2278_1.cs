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

        // 2. Build a filter that contains an <feConvolveMatrix> element
        var filterBuilder = new SVGFilterElementBuilder()
            .FeConvolveMatrix()                     // start <feConvolveMatrix>
                .KernelUnitLength(2.0, 3.0)          // set kernelUnitLengthX = 2, kernelUnitLengthY = 3
                .KernelMatrix(0, -1, 0, -1, 5, -1, 0, -1, 0) // a simple edge‑detect kernel
                .Build();                           // finish the <feConvolveMatrix> element

        // 3. Append the filter to the document’s <defs> section
        var defs = doc.RootElement.AppendChild(new SVGDefsElement(doc));
        defs.AppendChild(filterBuilder);

        // 4. Retrieve the created <feConvolveMatrix> element
        var fe = (SVGFEConvolveMatrixElement)filterBuilder.Element;

        // 5. Read the X component of kernelUnitLength
        SVGAnimatedNumber kx = fe.KernelUnitLengthX;
        Console.WriteLine($"kernelUnitLengthX = {kx.BaseVal}");

        // (optional) Save the SVG to see the generated markup
        doc.Save("convolveMatrix.svg");
    }
}
