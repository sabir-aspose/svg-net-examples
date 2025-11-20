using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load a simple SVG that contains a <path> element.
        //    (You can replace the string with a file path.)
        var svg = new SVGDocument(
            @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>
                <path d='M 50 60 L 150 60 L 150 160 Z' />
              </svg>");

        // 2. Get the first <path> element.
        SVGPathElement pathElem = (SVGPathElement)svg.GetElementsByTagName("path")[0];

        // 3. Access its static path‑segment list.
        SVGPathSegList segList = pathElem.PathSegList;

        // 4. Scan the list for an absolute moveto segment.
        foreach (SVGPathSeg seg in segList)
        {
            if (seg.PathSegType == SVGPathSeg.PATHSEG_MOVETO_ABS)
            {
                // 5. The segment is of type SVGPathSegMovetoAbs – cast to read X/Y.
                var moveAbs = (SVGPathSegMovetoAbs)seg;
                Console.WriteLine($"Absolute moveto found: X = {moveAbs.X}, Y = {moveAbs.Y}");
            }
        }
    }
}
