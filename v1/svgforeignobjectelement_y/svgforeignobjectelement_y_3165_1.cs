using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <foreignObject>.
        var doc = new SVGDocument("foreignObject.svg");

        // 2. Find the first <foreignObject> element.
        //    (Any DOM query method can be used – here we simply walk the tree.)
        SVGForeignObjectElement foreignObj = null;
        foreach (var node in doc.GetElementsByTagName("foreignObject"))
        {
            foreignObj = node as SVGForeignObjectElement;
            if (foreignObj != null) break;
        }

        if (foreignObj == null)
        {
            Console.WriteLine("No <foreignObject> element found.");
            return;
        }

        // 3. Access the Y property (SVGAnimatedLength) and read its base value.
        SVGAnimatedLength yLength = foreignObj.Y;          // <-- the property we are interested in
        var yBase = yLength.BaseVal;                      // base (static) length
        Console.WriteLine($"<foreignObject> y = {yBase.Value}{yBase.UnitType}");

        // 4. (Optional) If the element were animated you could also read the animated value:
        // var yAnim = yLength.AnimVal;
        // Console.WriteLine($"Animated y = {yAnim.Value}{yAnim.UnitType}");
    }
}
