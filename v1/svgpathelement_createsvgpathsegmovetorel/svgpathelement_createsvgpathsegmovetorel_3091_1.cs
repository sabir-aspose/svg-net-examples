using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an empty SVG document (or create a new one)
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the segments
        var path = new SVGPathElement(doc);
        doc.RootElement.AppendChild(path);

        // 3. Create a relative moveto segment: move 30 units right, 20 units down
        SVGPathSegMovetoRel moveto = path.CreateSVGPathSegMovetoRel(30f, 20f);

        // 4. (optional) inspect the segment
        Console.WriteLine($"Segment type : {moveto.PathSegTypeAsLetter}"); // prints "m"
        Console.WriteLine($"Relative X   : {moveto.X}");
        Console.WriteLine($"Relative Y   : {moveto.Y}");

        // 5. Build a segment list – you can add more segments in the same way
        var segList = new SVGPathSegList(new List<SVGPathSeg> { moveto });

        // 6. Assign the list to the path's "d" attribute (the property name is "PathSegList")
        //    The property is part of SVGPathElement in Aspose.SVG (not shown in the excerpt,
        //    but it is the standard way to set the path data).
        path.PathSegList = segList;

        // 7. Save the SVG to verify the result
        doc.Save("moveto_example.svg");
    }
}
