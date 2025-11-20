using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // contains SVGForeignObjectElement

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <foreignObject> element.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <foreignObject> element.
        var foreign = doc.GetElementsByTagName("foreignObject")[0] as SVGForeignObjectElement;
        if (foreign == null)
        {
            Console.WriteLine("No <foreignObject> element found.");
            return;
        }

        // 3. Access the Height property (SVGAnimatedLength).
        SVGAnimatedLength heightAnim = foreign.Height;

        // 4. The actual numeric height is stored in the BaseVal of the animated length.
        //    (BaseVal is the static value when the element is not animated.)
        var heightValue = heightAnim.BaseVal.Value;          // e.g. 200
        var heightUnit  = heightAnim.BaseVal.UnitType;       // e.g. LengthType.Px

        Console.WriteLine($"foreignObject height = {heightValue}{heightUnit}");
    }
}
