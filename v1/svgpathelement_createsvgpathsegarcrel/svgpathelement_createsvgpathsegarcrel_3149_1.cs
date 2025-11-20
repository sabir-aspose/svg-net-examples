using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document (empty)
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold our segments
        var path = new SVGPathElement(doc);
        doc.RootElement.AppendChild(path);

        // 3. Build a relative arc segment:
        //    a 50 50 0 1 0 100 0   (relative end point (100,0), radii 50,50)
        SVGPathSegArcRel arcSeg = path.CreateSVGPathSegArcRel(
            x: 100f,          // relative X
            y: 0f,            // relative Y
            r1: 50f,          // radius on X‑axis
            r2: 50f,          // radius on Y‑axis
            angle: 0f,        // rotation angle
            largeArcFlag: true,
            sweepFlag: false);

        // 4. Put the segment into a segment list
        var segList = new SVGPathSegList(new[] { arcSeg });

        // 5. Assign the list to the path element
        //    (the property is called PathSegList in Aspose.SVG)
        path.PathSegList = segList;

        // 6. (Optional) Write the SVG to a file to see the result
        doc.Save("arc-relative.svg");
        Console.WriteLine("SVG with a relative arc has been saved.");
    }
}
