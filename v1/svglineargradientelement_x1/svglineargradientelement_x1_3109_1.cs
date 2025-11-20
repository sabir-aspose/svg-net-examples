using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;   // LengthType, SVGAnimatedLength

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <linearGradient> element and set its start‑point X coordinate.
        var gradientBuilder = new SVGLinearGradientElementBuilder()
                                  .X1(0, LengthType.Px)      // x1 = 0 px
                                  .Y1(0, LengthType.Px)      // (optional, shown for completeness)
                                  .X2(200, LengthType.Px)    // x2 = 200 px
                                  .Y2(0, LengthType.Px);

        // 3. Convert the builder into an actual element and add it to <defs>.
        var defs = doc.RootElement.AppendChild(doc.CreateElement("defs"));
        var gradientElement = (SVGLinearGradientElement)gradientBuilder.Build(); // Build() returns the element
        defs.AppendChild(gradientElement);

        // 4. Read the X1 value via the SVGLinearGradientElement.X1 property.
        SVGAnimatedLength x1 = gradientElement.X1;
        double value = x1.BaseVal.Value;          // numeric part (0)
        LengthUnit unit = x1.BaseVal.UnitType;    // unit (px)

        Console.WriteLine($"Gradient start X (x1) = {value}{unit}");
        // Output: Gradient start X (x1) = 0px
    }
}
