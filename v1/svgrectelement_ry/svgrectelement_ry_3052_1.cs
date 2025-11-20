using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;          // contains SVGRectElement, SVGAnimatedLength, etc.

class Program
{
    static void Main()
    {
        // 1️⃣ Build a <rect> with a vertical corner radius (ry = 12 px)
        var rectBuilder = new SVGRectElementBuilder()
            .X(20)                     // x‑position
            .Y(30)                     // y‑position
            .Width(150)                // width
            .Height(80)                // height
            .Ry(12, LengthType.Px);    // set ry = 12 px (vertical radius)

        // 2️⃣ Create the actual SVGRectElement instance
        SVGRectElement rect = rectBuilder.Build();

        // 3️⃣ Read the ry value through the Ry property
        SVGAnimatedLength ryAnimated = rect.Ry;

        // The base (non‑animated) value is stored in BaseVal.
        // (BaseVal, Value and UnitType are members of SVGLength – part of the API.)
        double ryValue = ryAnimated.BaseVal.Value;
        LengthUnit ryUnit = ryAnimated.BaseVal.UnitType;   // e.g., LengthUnit.Px

        Console.WriteLine($"ry = {ryValue} {ryUnit}");
    }
}
