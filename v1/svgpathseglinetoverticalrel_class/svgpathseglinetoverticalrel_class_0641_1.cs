using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document (or load an existing one)
        var svgDoc = new SVGDocument();

        // 2. Create a <path> element that will hold the segment
        var path = new SVGPathElement(svgDoc);
        svgDoc.Root.AppendChild(path);

        // 3. Create a stand‑alone relative‑vertical‑lineto segment (v 30)
        //    The value is the relative Y offset from the current point.
        SVGPathSegLinetoVerticalRel vSeg = path.CreateSVGPathSegLinetoVerticalRel(30f);

        // 4. You can change the offset later if needed
        vSeg.Y = 45f;               // now the command is “v 45”

        // 5. Inspect the segment type – it is always the letter “v”
        Console.WriteLine($"Segment type: {vSeg.PathSegTypeAsLetter}"); // prints: v
        Console.WriteLine($"Relative Y offset: {vSeg.Y}");

        // 6. Add the segment to the path’s segment list
        //    (SVGPathSegList has a constructor that accepts an IEnumerable<SVGPathSeg>)
        var segList = new SVGPathSegList(new SVGPathSeg[] { vSeg });
        path.PathSegList = segList;   // now the <path> contains the “v 45” command

        // 7. Save the SVG (optional)
        svgDoc.Save("vertical_rel.svg");

        // 8. Clean up
        vSeg.Dispose();
    }
}
