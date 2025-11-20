using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <use> element.
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <use> element in the document.
        //    (Any DOM‑search method can be used – here we simply walk the tree.)
        SVGUseElement use = null;
        foreach (var node in doc.GetElementsByTagName("use"))
        {
            use = node as SVGUseElement;
            if (use != null) break;
        }

        if (use == null)
        {
            Console.WriteLine("<use> element not found.");
            return;
        }

        // 3. Read the current ‘y’ attribute (vertical offset).
        SVGAnimatedLength yAttr = use.Y;               // <-- the property we are interested in
        Console.WriteLine($"Original y = {yAttr.BaseVal.Value} {yAttr.BaseVal.UnitType}");

        // 4. Change the vertical offset to 50 px.
        //    The base value of the animated length is mutable.
        yAttr.BaseVal.Value = 50;
        yAttr.BaseVal.UnitType = SVGUnitTypes.SVG_UNIT_TYPE_PX;

        // 5. Save the modified SVG.
        doc.Save("output.svg");
        Console.WriteLine("Modified SVG saved as output.svg");
    }
}
