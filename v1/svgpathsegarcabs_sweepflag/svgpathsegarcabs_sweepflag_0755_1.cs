using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class SweepFlagDemo
{
    static void Main()
    {
        // 1. Create a new SVG document (or load an existing one)
        var doc = new SVGDocument();

        // 2. Create a <path> element that will hold the arc segment
        var path = doc.CreateElement("path") as SVGPathElement;
        doc.RootNode.AppendChild(path);

        // 3. Build an absolute arc segment (A command)
        //    end point (x,y) = (150,100)
        //    radii (r1,r2)   = (80,80)
        //    rotation angle  = 0°
        //    largeArcFlag   = false (use the smaller arc)
        //    sweepFlag      = true  (clockwise – this is the property we are interested in)
        SVGPathSegArcAbs arc = path.CreateSVGPathSegArcAbs(
            x: 150f,
            y: 100f,
            r1: 80f,
            r2: 80f,
            angle: 0f,
            largeArcFlag: false,
            sweepFlag: true);   // <-- SweepFlag set at creation

        // 4. Add the segment to the path’s segment list
        path.PathSegList.AppendItem(arc);

        // 5. Later you can read or modify the flag
        Console.WriteLine($"Initial SweepFlag = {arc.SweepFlag}"); // true

        // Flip the direction of the arc
        arc.SweepFlag = false;
        Console.WriteLine($"Modified SweepFlag = {arc.SweepFlag}"); // false

        // 6. Save the SVG to see the effect
        doc.Save("arc-sweep-flag.svg");
    }
}
