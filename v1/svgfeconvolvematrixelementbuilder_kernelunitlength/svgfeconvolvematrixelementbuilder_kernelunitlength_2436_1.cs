using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter that will contain the feConvolveMatrix primitive
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "blurFilter");
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feConvolveMatrix> element
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            // set the kernel unit length to 2 (dx) and 3 (dy)
            .KernelUnitLength(dx: 2.0, dy: 3.0)
            // a simple 3×3 sharpening kernel
            .KernelMatrix(
                0, -1, 0,
               -1, 5, -1,
                0, -1, 0)
            // optional: centre of the kernel
            .TargetX(1)
            .TargetY(1);

        // 4. Obtain the built element and add it to the filter
        SVGFEConvolveMatrixElement feConvolve = convolveBuilder.Build();
        filter.AppendChild(feConvolve);

        // 5. Apply the filter to a rectangle so we can see the effect
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#blurFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("ConvolveMatrixExample.svg");
    }
}
