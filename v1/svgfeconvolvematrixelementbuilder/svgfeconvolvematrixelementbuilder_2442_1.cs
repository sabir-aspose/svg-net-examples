using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build a <feConvolveMatrix> element
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            // a 3×3 sharpening kernel
            .KernelMatrix( 0, -1,  0,
                         -1,  5, -1,
                          0, -1,  0)
            .Bias(0)               // no bias
            .TargetX(1)            // centre of the 3×3 matrix
            .TargetY(1)
            .PreserveAlpha(true); // keep original alpha

        // 3. Create a <filter> element and add the convolution primitive
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("sharpen")
            .AddPrimitive(convolveBuilder);   // Add the built <feConvolveMatrix>

        // 4. Append the filter to the document’s <defs> section
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        defs.AppendChild(filterBuilder.Build());

        // 5. Draw a rectangle and apply the filter
        var rect = new SVGRectElementBuilder()
            .X(20).Y(20).Width(200).Height(150)
            .Fill("orange")
            .Filter("url(#sharpen)")
            .Build();

        doc.RootElement.AppendChild(rect);

        // 6. Save the result
        doc.Save("convolveMatrix.svg");
    }
}
