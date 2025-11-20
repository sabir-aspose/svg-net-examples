using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the defs section.
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var filter = (SVGFilterElement)defs.AppendChild(doc.CreateElement("filter"));
        filter.SetAttribute("id", "blurFilter");

        // 3. Build an <feGaussianBlur> primitive.
        var blurBuilder = new SVGFEGaussianBlurElementBuilder()
                              .StdDeviation(5);               // blur radius

        // 4. Append the built primitive to the filter.
        var blurElement = (SVGFEGaussianBlurElement)filter.AppendChild(blurBuilder.Build(doc));

        // 5. Give the primitive a result name (optional – here we set it manually).
        blurElement.SetAttribute("result", "blurResult");

        // 6. Read the result name through the Result property.
        string resultName = blurElement.Result.BaseVal;
        Console.WriteLine($"The blur primitive's result attribute is: {resultName}");

        // 7. Apply the filter to a rectangle (just to show usage).
        var rect = (SVGRectElement)doc.RootElement.AppendChild(doc.CreateElement("rect"));
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("filter", "url(#blurFilter)");

        // 8. Save the SVG.
        doc.Save("BlurExample.svg");
    }
}
