using System.Collections.Generic;
using Aspose.Svg;               // core SVG classes
using Aspose.Svg.Paths;        // SVGPathSeg* classes

class Program
{
    static void Main()
    {
        // 1. Create two path‑segment objects (relative line‑to commands)
        SVGPathSegLinetoRel seg1 = new SVGPathElement().CreateSVGPathSegLinetoRel(50f, 0f);
        SVGPathSegLinetoRel seg2 = new SVGPathElement().CreateSVGPathSegLinetoRel(0f, 50f);

        // 2. Put the segments into a list – using the IEnumerable ctor
        IEnumerable<SVGPathSeg> segCollection = new[] { seg1, seg2 };
        SVGPathSegList pathSegList = new SVGPathSegList(segCollection);

        // (Optional) you can also create an empty list and fill it later
        SVGPathSegList emptyList = new SVGPathSegList();

        // 3. Use the list – for example, assign it to a new <path> element
        SVGPathElement path = new SVGPathElement();
        path.PathSegList = pathSegList;   // PathSegList property exists on SVGPathElement

        // 4. Save the SVG (omitted here – focus is on the list usage)
    }
}
