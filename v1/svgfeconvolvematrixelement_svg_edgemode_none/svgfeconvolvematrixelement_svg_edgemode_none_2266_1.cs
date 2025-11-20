using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class ConvolveMatrixEdgeModeNone
{
    static void Main()
    {
        // 1. Load (or create) an SVG document.
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <filter> element that will hold the primitive.
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "blurAndConvolve");
        root.AppendChild(filter);

        // 3. Build a <feConvolveMatrix> primitive.
        //    The builder lets us set the kernel, divisor, etc.
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder(filter)
            .Divisor(1)                     // normalise the kernel sum
            .KernelMatrix(new float[] { 0, -1, 0, -1, 5, -1, 0, -1, 0 }) // simple sharpen
            // 4. Set edgeMode to “none” using the constant.
            .EdgeMode((EdgeMode)SVGFEConvolveMatrixElement.SVG_EDGEMODE_NONE);

        // 5. Append the built primitive to the filter.
        convolveBuilder.Build();

        // 6. Apply the filter to a rectangle (just to see the effect).
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#blurAndConvolve)");
        root.AppendChild(rect);

        // 7. Save the result.
        doc.Save("ConvolveEdgeModeNone.svg");
        Console.WriteLine("SVG saved – edgeMode='none' is applied.");
    }
}
