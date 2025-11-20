using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFEDisplacementMapElement
using Aspose.Svg.Dom;              // for SVGDocument

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <filter> with <feDisplacementMap>.
        //    (Replace the path with your own file.)
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <feDisplacementMap> element in the document.
        var displacementMap = doc.RootElement
                                 .GetElementsByTagName("feDisplacementMap")[0] 
                                 as SVGFEDisplacementMapElement;

        if (displacementMap == null)
        {
            Console.WriteLine("No <feDisplacementMap> element found.");
            return;
        }

        // 3. Read the Width property (SVGAnimatedLength).
        SVGAnimatedLength widthAnim = displacementMap.Width;

        // 4. The animated length can be accessed via its BaseVal (the static value).
        //    BaseVal is an SVGLength that gives the numeric value and its unit type.
        var baseLength = widthAnim.BaseVal;

        // 5. Output the width value and its unit.
        Console.WriteLine($"<feDisplacementMap> width = {baseLength.Value} {baseLength.UnitType}");
        // UnitType corresponds to constants defined in SVGUnitTypes (e.g., USER_SPACE_ON_USE, OBJECT_BOUNDING_BOX).

        // 6. (Optional) If the width is animated, you could also inspect the AnimVal property.
        //    var animatedLength = widthAnim.AnimVal;
    }
}
