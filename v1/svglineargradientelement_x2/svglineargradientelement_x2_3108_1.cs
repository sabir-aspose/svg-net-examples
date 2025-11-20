using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;   // for LengthType

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <linearGradient> element.
        //    X1 = start‑point x (0 px), X2 = end‑point x (200 px).
        var gradBuilder = new SVGLinearGradientElementBuilder()
                              .X1(0, LengthType.Px)          // start point (optional)
                              .X2(200, LengthType.Px);       // <-- sets the x2 attribute

        // 3. Build the element and add it to the document.
        SVGLinearGradientElement gradient = gradBuilder.Build(doc);
        gradient.Id = "myGrad";                     // give it an id for later use
        doc.RootElement.AppendChild(gradient);

        // 4. Read back the X2 value via the SVGLinearGradientElement.X2 property.
        SVGAnimatedLength x2 = gradient.X2;         // property from the context
        double   x2Value = x2.BaseVal.Value;       // numeric part
        LengthType x2Unit = x2.BaseVal.UnitType;   // unit (Px in this case)

        Console.WriteLine($"Gradient end‑point X2 = {x2Value} {x2Unit}");

        // 5. (Optional) Save the SVG so you can see the gradient definition.
        doc.Save("gradient_example.svg");
    }
}
