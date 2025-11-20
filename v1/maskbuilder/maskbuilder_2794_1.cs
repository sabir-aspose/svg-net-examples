using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a MaskBuilder instance
        var mask = new MaskBuilder()
            // 2️⃣ Identify the <mask> element that will be used (its id in the SVG)
            .MaskSourceId("myMask")
            // 3️⃣ Set where the mask is placed (10 px from left, 20 px from top)
            .Position(10, 20, LengthType.Px)
            // 4️⃣ Define the size of the mask (150 px × 100 px)
            .BackgroundSize(150, 100, LengthType.Px)
            // 5️⃣ Choose the geometry box that limits the mask (border‑box in this case)
            .GeometryBox(GeometryBox.BorderBox)
            // 6️⃣ Set the compositing operator (source‑over is the default)
            .CompositingOperator(CompositingOperator.SourceOver);

        // 7️⃣ Build the CSS mask string
        string cssMask = mask.Build();

        // 8️⃣ Apply the mask to an SVG element (example: a rectangle)
        var doc = new SVGDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "red");
        // Apply the generated mask CSS
        rect.SetAttribute("style", $"mask: {cssMask};");

        doc.Root.AppendChild(rect);
        doc.Save("MaskedRectangle.svg");
    }
}
