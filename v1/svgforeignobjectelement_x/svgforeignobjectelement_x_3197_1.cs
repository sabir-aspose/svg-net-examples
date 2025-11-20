using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Svg;   // contains SVGForeignObjectElement, SVGAnimatedLength

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a <foreignObject> element.
        using var doc = new SVGDocument("foreignObject.svg");

        // 2. Locate the first <foreignObject> element.
        //    (GetElementsByTagName returns a live NodeList – we take the first item.)
        var foreign = (SVGForeignObjectElement)doc.RootElement
                                            .GetElementsByTagName("foreignObject")[0];

        // 3. Access the X attribute via the X property.
        SVGAnimatedLength xAttr = foreign.X;

        // 4. Read the static (base) value of the length.
        //    SVGAnimatedLength exposes BaseVal (the value you wrote in the SVG).
        //    BaseVal is an SVGLength that has Value (numeric part) and UnitType.
        Console.WriteLine($"foreignObject X = {xAttr.BaseVal.Value} {xAttr.BaseVal.UnitType}");
    }
}
