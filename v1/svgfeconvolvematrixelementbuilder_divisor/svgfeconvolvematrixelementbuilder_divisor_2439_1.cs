using System;
using Aspose.Svg;
using Aspose.Svg.Saving;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class ConvolveMatrixDemo
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Define a simple filter that sharpens the image
        var filter = new SVGFilterElementBuilder()
                         .Id("sharpen")
                         .AddChild(builder => builder
                             .CreateFEConvolveMatrix()
                             // kernel that emphasizes the centre pixel
                             .KernelMatrix(0, -1, 0,
                                           -1, 5, -1,
                                            0, -1, 0)
                             // scale the convolution result (sum of kernel = 1)
                             .Divisor(1)               // <-- the API we are demonstrating
                             .Bias(0)                  // optional, no bias
                             .TargetX(1)               // centre of the 3×3 kernel
                             .TargetY(1));

        // 3. Append the filter definition to <defs>
        var defs = new SVGDefsElementBuilder().AddChild(filter).Build();
        doc.RootElement.AppendChild(defs);

        // 4. Create a rectangle that will be filtered
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("orange")
                       .Filter("url(#sharpen)")
                       .Build();

        doc.RootElement.AppendChild(rect);

        // 5. Save the SVG
        doc.Save("ConvolveMatrix.svg", new SvgSaveOptions(SvgFileFormat.Svg));
    }
}
