using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold our segment.
        var path = new SVGPathElement(doc);

        // 3. Create an absolute vertical‑lineto segment (V 120).
        //    The segment is parent‑less at this point.
        SVGPathSegLinetoVerticalAbs vSeg = path.CreateSVGPathSegLinetoVerticalAbs(120f);

        // 4. (Optional) change the Y coordinate after creation.
        vSeg.Y = 150f;   // now the command will be "V 150"

        // 5. Build a segment list that contains the single segment.
        SVGPathSegList segList = new SVGPathSegList(new List<SVGPathSeg> { vSeg });

        // 6. Assign the list to the path element.
        //    The property name that holds the list is "PathSegList".
        path.PathSegList = segList;

        // 7. Add the path element to the document root.
        doc.RootElement.AppendChild(path);

        // 8. Save the SVG – you will see a vertical line from (0,0) to (0,150).
        doc.Save("VerticalLine.svg");
        Console.WriteLine("SVG saved as VerticalLine.svg");
    }
}
