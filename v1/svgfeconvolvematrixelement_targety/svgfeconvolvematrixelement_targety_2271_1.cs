using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <feConvolveMatrix> filter primitive.
        //    – a 3×3 sharpening kernel
        //    – set targetX = 1 (center column)
        //    – set targetY = 1 (center row)   <-- the property we are interested in
        var convolveBuilder = new SVGFEConvolveMatrixElementBuilder()
                                  .KernelMatrix(
                                      0, -1, 0,
                                     -1, 5, -1,
                                      0, -1, 0)   // kernel values
                                  .TargetX(1)                // X‑coordinate of the target pixel
                                  .TargetY(1);               // Y‑coordinate of the target pixel

        // 3. Wrap the primitive in a <filter> element.
        var filterBuilder = new SVGFilterElementBuilder()
                                .Id("sharpenFilter")
                                .AddChild(convolveBuilder);

        // 4. Build the filter element and attach it to the SVG root.
        SVGFilterElement filter = filterBuilder.Build();
        doc.RootElement.AppendChild(filter);

        // 5. (Optional) Inspect the TargetY value via the element API.
        var fe = (SVGFEConvolveMatrixElement)filter.GetElementsByTagName("feConvolveMatrix")[0];
        Console.WriteLine($"TargetY = {fe.TargetY.BaseVal}");   // prints 1

        // 6. Save the SVG (the filter can later be referenced from graphics).
        doc.Save("output.svg");
    }
}
