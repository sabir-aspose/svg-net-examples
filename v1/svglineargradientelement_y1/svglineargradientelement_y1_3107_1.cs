using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.DataTypes;   // LengthType enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Build a <linearGradient> element.
        var gradientBuilder = new SVGLinearGradientElementBuilder()
            .X1(0, LengthType.Px)      // start point x
            .Y1(20, LengthType.Px)     // start point y  <-- we set Y1 here
            .X2(0, LengthType.Px)      // end point x
            .Y2(120, LengthType.Px)    // end point y
            .AddStop(0.0, "#ff0000")   // red at 0%
            .AddStop(1.0, "#0000ff");  // blue at 100%

        // 3. Append the gradient to the document’s <defs> section.
        var defs = doc.RootElement.GetElementsByTagName("defs")[0] as SVGDefsElement;
        if (defs == null)
        {
            defs = new SVGDefsElement(doc);
            doc.RootElement.AppendChild(defs);
        }

        // Build the actual element and add it to <defs>.
        SVGLinearGradientElement gradient = gradientBuilder.Build();   // Build() creates the element
        defs.AppendChild(gradient);

        // 4. Read the Y1 value from the created element.
        SVGAnimatedLength y1 = gradient.Y1;
        double y1Value = y1.BaseVal.Value;          // numeric part
        LengthType y1Unit = y1.BaseVal.UnitType;   // unit (Px, Percent, …)

        Console.WriteLine($"Gradient start‑point Y1 = {y1Value} {y1Unit}");
    }
}
