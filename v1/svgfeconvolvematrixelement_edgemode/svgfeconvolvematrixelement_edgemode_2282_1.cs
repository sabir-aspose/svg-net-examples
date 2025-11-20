using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a simple 3×3 sharpening kernel
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
            .KernelMatrix("0 -1 0 -1 5 -1 0 -1 0")   // matrix values
            .Divisor(1)                               // normalise factor
            .EdgeMode(EdgeMode.Duplicate);            // <-- set edgeMode

        // 3. Add the filter primitive to a <filter> element
        var filter = doc.CreateElement("filter") as SVGFilterElement;
        filter.SetAttribute("id", "sharpen");
        filter.AppendChild(convolveBuilder.Build());

        // 4. Append the filter definition to <defs>
        var defs = doc.CreateElement("defs") as SVGDefsElement;
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 5. Create a rectangle and apply the filter
        var rect = doc.CreateElement("rect") as SVGRectElement;
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "180");
        rect.SetAttribute("height", "180");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#sharpen)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG (or render it)
        doc.Save("convolve_edgeMode.svg");
    }
}
