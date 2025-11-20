using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // 2. Find the first <path> element
        var pathElement = (SVGPathElement)doc.RootElement.GetElementsByTagName("path")[0];

        // 3. Create a relative lineto segment: move 30 units right, 20 units down
        SVGPathSegLinetoRel relLine = pathElement.CreateSVGPathSegLinetoRel(30f, 20f);

        // 4. Inspect the segment
        Console.WriteLine($"Command: {relLine.PathSegTypeAsLetter}"); // prints "l"
        Console.WriteLine($"Relative X: {relLine.X}, Y: {relLine.Y}");

        // 5. Add the segment to the path’s segment list
        //    (SVGPathSegList has a constructor that accepts IEnumerable<SVGPathSeg>)
        var newSegList = new SVGPathSegList(pathElement.PathSegList);
        newSegList.Add(relLine);                     // <-- Add the new segment
        pathElement.PathSegList = newSegList;        // <-- Assign back to the element

        // 6. Save the modified SVG
        doc.Save("output.svg");
    }
}
