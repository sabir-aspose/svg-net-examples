using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an absolute cubic‑Bezier segment.
        var cubic = new SVGPathSegCurvetoCubicAbs
        {
            // End point of the curve
            X = 300,
            Y = 150,

            // First control point (absolute)
            X1 = 200,
            // Y1 is inherited from the base class (not shown in the excerpt).

            // SECOND control point – X2 is the property we are interested in.
            X2 = 250
            // Y2 would be set in the same way if needed (not listed in the excerpt).
        };

        // 2. Put the segment into a segment list.
        var segList = new SVGPathSegList(new List<SVGPathSeg> { cubic });

        // 3. (Optional) Assign the list to a <path> element's "d" attribute.
        //    The actual creation of the <path> element is omitted because the
        //    excerpt does not contain those APIs, but the segment list is now
        //    ready to be used wherever an SVGPathSegList is required.
    }
}
