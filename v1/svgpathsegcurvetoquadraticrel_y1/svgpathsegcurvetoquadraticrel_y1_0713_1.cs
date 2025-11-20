using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class QuadraticSegDemo
{
    static void Main()
    {
        // 1. Load an existing SVG document.
        var doc = new SVGDocument("input.svg");

        // 2. Get the first <path> element in the document.
        var pathElement = (SVGPathElement)doc.RootElement
                                            .GetElementsByTagName("path")[0];

        // 3. Access the list of path segments.
        SVGPathSegList segList = pathElement.PathSegList;

        // 4. Iterate over the segments and look for a relative quadratic curve.
        foreach (SVGPathSeg seg in segList)
        {
            if (seg is SVGPathSegCurvetoQuadraticRel quadSeg)
            {
                // 5a. Read the relative Y coordinate of the end point.
                float endY = quadSeg.Y;
                Console.WriteLine($"Original end‑point Y: {endY}");

                // 5b. (If the property exists) read the control‑point Y.
                // The documentation does not describe Y1, so we check at runtime.
                var type = quadSeg.GetType();
                var y1Prop = type.GetProperty("Y1");
                if (y1Prop != null)
                {
                    float ctrlY = (float)y1Prop.GetValue(quadSeg);
                    Console.WriteLine($"Control‑point Y (Y1): {ctrlY}");
                }

                // 6. Modify the end‑point Y (move the curve 10 units down).
                quadSeg.Y = endY + 10f;
            }
        }

        // 7. Save the modified SVG.
        doc.Save("output.svg");
    }
}
