using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class PreserveAlphaDemo
{
    static void Main()
    {
        // 1. Load a simple SVG (or create a new one)
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "80");
        rect.SetAttribute("height", "80");
        rect.SetAttribute("fill", "orange");
        doc.RootElement.AppendChild(rect);

        // 2. Build a filter that uses feConvolveMatrix
        var filter = new SVGFilterElementBuilder()
                         .Id("blurFilter")
                         .AddFeConvolveMatrix(
                             new SVGFEConvolveMatrixElementBuilder()
                                 .KernelMatrix(new[] { 0, -1, 0, -1, 5, -1, 0, -1, 0 }) // simple sharpening kernel
                                 .PreserveAlpha(true)          // <‑‑ keep original alpha
                                 .TargetX(1).TargetY(1)        // centre of the 3×3 kernel
                                 .Result("output"))
                         .Build();

        // 3. Append the filter definition to <defs>
        var defs = doc.CreateElement("defs");
        defs.AppendChild(filter);
        doc.RootElement.AppendChild(defs);

        // 4. Apply the filter to the rectangle
        rect.SetAttribute("filter", "url(#blurFilter)");

        // 5. (Optional) read back the PreserveAlpha value from the element
        var fe = (SVGFEConvolveMatrixElement)filter.GetElementsByTagName("feConvolveMatrix")[0];
        bool preserveAlpha = fe.PreserveAlpha.BaseVal;   // SVGAnimatedBoolean -> BaseVal gives the bool
        Console.WriteLine($"preserveAlpha = {preserveAlpha}");

        // 6. Save the result
        doc.Save("output.svg");
    }
}
