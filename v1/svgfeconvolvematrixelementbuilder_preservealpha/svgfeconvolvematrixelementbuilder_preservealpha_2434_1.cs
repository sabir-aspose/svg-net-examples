using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class PreserveAlphaDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter that will contain the feConvolveMatrix primitive
        var filter = new SVGFilterElement(doc);
        filter.Id = "convolveFilter";

        // 3. Build the <feConvolveMatrix> element
        var convolve = new SVGFEConvolveMatrixElementBuilder()
            // a 3×3 edge‑detect kernel
            .KernelMatrix(0, -1, 0,
                         -1, 5, -1,
                          0, -1, 0)
            // keep the original alpha channel
            .PreserveAlpha(true)
            // optional: centre of the kernel
            .TargetX(1)
            .TargetY(1);

        // 4. Add the built primitive to the filter
        filter.PrimitiveElements.Add(convolve.Build());

        // 5. Add the filter to the document’s <defs>
        doc.RootElement.AppendChild(filter);

        // 6. Create a rectangle that uses the filter
        var rect = new SVGRectElement(doc)
        {
            X = 10, Y = 10, Width = 200, Height = 100,
            Fill = new SVGPaint("red"),
            Filter = new SVGAnimatedString($"url(#{filter.Id})")
        };
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("PreserveAlphaExample.svg");
    }
}
