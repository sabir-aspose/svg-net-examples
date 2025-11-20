using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a relative vertical‑line‑to segment (v 30)
        SVGPathSegLinetoVerticalRel vSeg =
            new SVGPathElement().CreateSVGPathSegLinetoVerticalRel(30f);

        // 2. Inspect the created segment
        Console.WriteLine($"Command letter : {vSeg.PathSegTypeAsLetter}"); // prints "v"
        Console.WriteLine($"Relative Y     : {vSeg.Y}");

        // 3. (Optional) put the segment into a segment list
        var segList = new SVGPathSegList(new SVGPathSeg[] { vSeg });

        // 4. Create a <path> element and assign the segment list as its data
        var doc   = new SVGDocument();
        var path  = new SVGPathElement(doc);
        path.PathSegList = segList;          // attaches the “v 30” command
        doc.Root.AppendChild(path);

        // 5. Save the SVG (shows a vertical line 30 units down from the current point)
        doc.Save("vertical_rel.svg");
    }
}
