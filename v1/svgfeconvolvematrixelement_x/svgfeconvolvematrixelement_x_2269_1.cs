using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class ConvolveMatrixDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element
        var filter = doc.CreateElementNS(SVGNamespace.SVG, "filter") as SVGFilterElement;
        filter.SetAttribute("id", "blur3x3");

        // 3. Build the <feConvolveMatrix> primitive
        var convolve = new SVGFEConvolveMatrixElementBuilder()
            .TargetX(1)                     // column of the kernel that is the target pixel
            .TargetY(1)                     // row of the kernel that is the target pixel
            .KernelMatrix(               // 3×3 sharpening kernel
                0, -1,  0,
               -1,  5, -1,
                0, -1,  0)
            .Build(doc);                    // returns an SVGFEConvolveMatrixElement

        // 4. Append the primitive to the filter
        filter.AppendChild(convolve);
        doc.RootElement.AppendChild(filter);

        // 5. Create a rectangle that uses the filter
        var rect = doc.CreateElementNS(SVGNamespace.SVG, "rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#blur3x3)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("ConvolveMatrixExample.svg");
        Console.WriteLine("SVG file created.");
    }
}
