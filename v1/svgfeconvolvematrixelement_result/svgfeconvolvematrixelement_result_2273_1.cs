using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class ConvolveResultDemo
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains a convolution primitive.
        var filter = new SVGFilterElementBuilder()
            .Id("myFilter")
            .Width(200).Height(200)               // optional size
            .Build(doc);

        // 3. Add the <feConvolveMatrix> primitive.
        var conv = new SVGFEConvolveMatrixElementBuilder()
            .KernelMatrix(0, -1, 0, -1, 5, -1, 0, -1, 0) // simple sharpening kernel
            .Result("convOut")                           // <-- set the result name
            .Build(filter);

        // 4. Use the convolution result in a second primitive (e.g., Gaussian blur).
        var blur = new SVGFEGaussianBlurElementBuilder()
            .In1("convOut")               // refer to the previous primitive's result
            .StdDeviation(2)
            .Result("blurOut")
            .Build(filter);

        // 5. Apply the filter to a rectangle.
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(180).Height(180)
            .Fill("orange")
            .Filter("url(#myFilter)")
            .Build(doc);

        // 6. Save the SVG.
        doc.Save("ConvolveResultDemo.svg");
    }
}
