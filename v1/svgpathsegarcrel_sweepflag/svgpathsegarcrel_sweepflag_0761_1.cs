using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document.
        var path = doc.CreateElement("path") as SVGPathElement;
        doc.Root.AppendChild(path);

        // 3. Build a relative arc segment (a) with the desired parameters.
        //    x, y – relative end point; r1, r2 – radii; angle – rotation;
        //    largeArcFlag – which of the two large‑arc options;
        //    sweepFlag – direction of the sweep (the property we are interested in).
        SVGPathSegArcRel arc = path.CreateSVGPathSegArcRel(
            x: 100,               // relative X of end point
            y: 0,                 // relative Y of end point
            r1: 50,               // x‑axis radius
            r2: 50,               // y‑axis radius
            angle: 0,             // ellipse rotation
            largeArcFlag: false, // use the small‑arc option
            sweepFlag: true);     // **clockwise** sweep

        // 4. The SweepFlag can be read or changed later:
        Console.WriteLine($"Initial SweepFlag = {arc.SweepFlag}"); // true

        // Flip the direction to counter‑clockwise.
        arc.SweepFlag = false;
        Console.WriteLine($"Modified SweepFlag = {arc.SweepFlag}"); // false

        // 5. Add the segment to the path’s segment list.
        path.PathSegList.AppendItem(arc);

        // (Optional) Save the SVG to see the result.
        doc.Save("arc-example.svg");
    }
}
