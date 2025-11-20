using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // Load a simple SVG that already contains a <path> element.
        var doc = new SvgDocument("input.svg");

        // Get the first <path> element (assume it exists).
        var path = (SvgPathElement)doc.GetElementsByTagName("path")[0];

        // The PathData property holds a collection of SVGPathSeg objects.
        // Find the first relative arc segment (SVGPathSegArcRel).
        SVGPathSegArcRel arcSeg = null;
        foreach (var seg in path.PathData)
        {
            if (seg is SVGPathSegArcRel relArc)
            {
                arcSeg = relArc;
                break;
            }
        }

        if (arcSeg != null)
        {
            // Set the rotation angle of the ellipse to 45 degrees.
            arcSeg.Angle = 45.0f;

            // (Optional) change other arc parameters to see the effect.
            arcSeg.R1 = 80;          // x‑radius
            arcSeg.R2 = 40;          // y‑radius
            arcSeg.LargeArcFlag = true;
            arcSeg.SweepFlag = false;
        }

        // Save the modified SVG.
        doc.Save("output.svg");
    }
}
