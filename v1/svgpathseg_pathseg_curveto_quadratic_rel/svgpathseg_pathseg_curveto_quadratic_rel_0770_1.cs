using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1️⃣ Simple SVG that contains a relative quadratic curve (q 50 0 100 0)
        const string svgXml =
            @"<svg xmlns='http://www.w3.org/2000/svg' width='200' height='100'>
                  <path d='M10 10 q 50 0 100 0' stroke='black' fill='none'/>
              </svg>";

        // 2️⃣ Load the document from the string
        var doc = new SVGDocument();
        doc.LoadSvg(svgXml);

        // 3️⃣ Grab the first <path> element
        var pathElement = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 4️⃣ Iterate over its segment list
        foreach (SVGPathSeg seg in pathElement.PathSegList)
        {
            // 5️⃣ Detect a relative quadratic Bézier curveto
            if (seg.PathSegType == SVGPathSeg.PATHSEG_CURVETO_QUADRATIC_REL)
            {
                var qSeg = (SVGPathSegCurvetoQuadraticRel)seg; // safe cast
                Console.WriteLine(
                    $"Relative quadratic curve: control ({qSeg.X1},{qSeg.Y1}) → end ({qSeg.X2},{qSeg.Y2})");
            }
        }
    }
}
