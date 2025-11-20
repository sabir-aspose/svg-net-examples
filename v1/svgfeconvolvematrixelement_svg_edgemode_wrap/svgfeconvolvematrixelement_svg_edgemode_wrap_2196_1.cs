using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class ConvolveWrapDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build the feConvolveMatrix filter primitive
        var convolve = new SVGFEConvolveMatrixElementBuilder()
            .Divisor(1)                              // divisor = 1 (no scaling)
            .KernelMatrix(new float[] { 0, -1, 0,   // simple edge‑detect kernel
                                         -1, 4, -1,
                                          0, -1, 0 })
            .EdgeMode(EdgeMode.Wrap)                 // <-- use the “wrap” edge mode
            .Build();                                // returns SVGFEConvolveMatrixElement

        // 3. Create a <filter> element and attach the primitive
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "wrapFilter");
        filter.AppendChild(convolve);

        // 4. Add the filter to <defs>
        var defs = (SVGDefsElement)doc.CreateElement("defs");
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 5. Draw a rectangle that uses the filter
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#wrapFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("ConvolveWrap.svg");
    }
}
