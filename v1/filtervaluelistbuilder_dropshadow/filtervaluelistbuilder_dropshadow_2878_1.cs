using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Build a CSS filter that contains a drop‑shadow.
        var filterBuilder = new FilterValueListBuilder()
                                .DropShadow(offsetX: 5,   // 5 px to the right
                                            offsetY: 5,   // 5 px down
                                            stdDeviation: 3); // blur radius

        // The resulting string can be used in the "filter" CSS property.
        string cssFilter = filterBuilder.Build();   // "drop-shadow(5px 5px 3px)"

        // 2️⃣ Load an SVG document (any simple SVG will do).
        var doc = new SVGDocument("input.svg");

        // 3️⃣ Find the element you want to style – here we take the first <rect>.
        var rect = doc.RootElement.GetElementsByTagName("rect")[0];

        // 4️⃣ Apply the filter via the style attribute.
        rect.SetAttribute("style", $"filter:{cssFilter}");

        // 5️⃣ Save the modified SVG.
        doc.Save("output.svg");
    }
}
