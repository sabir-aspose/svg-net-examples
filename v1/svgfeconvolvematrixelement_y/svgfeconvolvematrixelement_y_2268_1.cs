using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the <defs> section.
        var defs   = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var filter = defs.AppendChild(doc.CreateElement("filter")) as SVGFilterElement;

        // 3. Create the <feConvolveMatrix> primitive.
        var convolve = filter.AppendChild(doc.CreateElement("feConvolveMatrix"))
                            as SVGFEConvolveMatrixElement;

        // 4. Set a simple kernel matrix (3×3 identity).
        convolve.Builder()
                .KernelMatrix(0, 0, 0,
                              0, 1, 0,
                              0, 0, 0);

        // 5. Explicitly set the 'y' attribute of the filter primitive.
        //    (The property itself is read‑only, so we set the attribute
        //     via the underlying element.)
        filter.SetAttribute("y", "30");   // 30 user‑units from the top

        // 6. Retrieve the Y value through the SVGFEConvolveMatrixElement.Y property.
        SVGAnimatedLength yAnimated = convolve.Y;
        Console.WriteLine($"Y attribute (raw): {yAnimated.Value}");
        Console.WriteLine($"Y attribute (base value): {yAnimated.BaseVal.Value}");

        // 7. Save the SVG (optional).
        doc.Save("convolve.svg");
    }
}
