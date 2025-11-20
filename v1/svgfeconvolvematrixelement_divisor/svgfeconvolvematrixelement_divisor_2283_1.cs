using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class ConvolveMatrixDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the root.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "blurFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feConvolveMatrix> primitive.
        //    The builder lets us set the kernel matrix and the divisor.
        new SVGFEConvolveMatrixElementBuilder(filter)
            .KernelMatrix( // 3×3 sharpening kernel
                0, -1,  0,
               -1,  5, -1,
                0, -1,  0)
            .Divisor(1)          // divide the sum by 1 (no change)
            .Bias(0)             // optional – default is 0
            .TargetX(1)          // centre of the kernel
            .TargetY(1);

        // 4. Apply the filter to a simple rectangle (for demonstration).
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#blurFilter)");
        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG.
        doc.Save("ConvolveMatrix.svg");
    }
}
