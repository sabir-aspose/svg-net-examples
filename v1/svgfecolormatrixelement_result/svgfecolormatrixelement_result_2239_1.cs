using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element and add it to the <defs> section.
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var filter = (SVGFilterElement)defs.AppendChild(doc.CreateElement("filter"));
        filter.SetAttribute("id", "myFilter");

        // 3. Build an <feColorMatrix> primitive inside the filter.
        var colorMatrix = new SVGFEColorMatrixElementBuilder(filter)
                              .TypeAndValues(ColorMatrixOperation.Matrix,
                                            // identity matrix (no colour change)
                                            1, 0, 0, 0, 0,
                                            0, 1, 0, 0, 0,
                                            0, 0, 1, 0, 0,
                                            0, 0, 0, 1, 0)
                              .Build();   // returns SVGFEColorMatrixElement

        // 4. (Optional) give the primitive a name that later primitives can refer to.
        //    The `Result` attribute is set through the normal DOM API.
        colorMatrix.SetAttribute("result", "matrixOut");

        // 5. Read the `Result` property – it returns an SVGAnimatedString.
        SVGAnimatedString resultName = colorMatrix.Result;
        Console.WriteLine($"feColorMatrix result name = '{resultName.BaseVal}'");
        // Output: feColorMatrix result name = 'matrixOut'

        // 6. Save the SVG (shows the filter in the file).
        doc.Save("filter_example.svg");
    }
}
