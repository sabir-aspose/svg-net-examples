using System;
using Aspose.Svg;
using Aspose.Svg.Builder;      // contains TransformBuilder

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SvgDocument("input.svg");

        // 2. Create a TransformBuilder and add a skewX of 30°
        var builder = new TransformBuilder()
                          .SkewX(30);          // ← the API we are demonstrating

        // (optional) chain more transforms, e.g. translate(20,10)
        // builder.Translate(20, 10);

        // 3. Get the final transform attribute string
        string transformAttr = builder.Build();   // e.g. "skewX(30)"

        // 4. Apply the transform to a specific element, e.g. the first <rect>
        var rect = doc.RootElement.GetElementsByTagName("rect")[0];
        rect.SetAttribute("transform", transformAttr);

        // 5. Save the modified SVG
        doc.Save("output.svg");
    }
}
