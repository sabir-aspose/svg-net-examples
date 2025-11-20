using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;   // for SVGFEConvolveMatrixElement

class Program
{
    static void Main()
    {
        // 1️⃣ Create a builder for the <feConvolveMatrix> element.
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            // a simple 3×3 sharpening kernel
            .KernelMatrix(
                0, -1, 0,
               -1, 5, -1,
                0, -1, 0)
            // set the target pixel position inside the kernel
            .TargetX(1)          // column index (the centre column)
            .TargetY(1)          // row index (the centre row, optional)

            // optional: keep the original alpha channel
            .PreserveAlpha(true);

        // 2️⃣ Build the concrete SVGFEConvolveMatrixElement instance.
        SVGFEConvolveMatrixElement convolveElement = convolveBuilder.Build();

        // 3️⃣ (Typical usage) Add the element to a filter definition.
        //    The surrounding filter creation code is omitted for brevity.
        //    Assume `filterBuilder` is an SVGFilterElementBuilder that you have.
        // filterBuilder.AddPrimitive(convolveElement);

        // The resulting filter can now be applied to any SVG graphic.
    }
}
