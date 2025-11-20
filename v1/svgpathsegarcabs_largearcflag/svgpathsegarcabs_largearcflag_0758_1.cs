using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // 1. Create an absolute arc segment.
        //    (Other required parameters – radii, rotation, end point – are omitted
        //     for brevity because they are not part of the retrieved documentation.)
        var arc = new SVGPathSegArcAbs();

        // 2. Set the large‑arc‑flag to true → the arc will be the >180° version.
        arc.LargeArcFlag = true;

        // 3. (Optional) you can also set the sweep‑flag, radii, etc.
        //    arc.SweepFlag = false;   // example
        //    arc.R1 = 50;              // radius‑x
        //    arc.R2 = 50;              // radius‑y
        //    arc.Angle = 0;            // x‑axis rotation
        //    arc.X = 200;              // end‑point X
        //    arc.Y = 100;              // end‑point Y

        // 4. Put the segment into a path‑segment list.
        var segList = new SVGPathSegList(new SVGPathSeg[] { arc });

        // 5. Create a simple SVG document that contains a <path> using the list.
        var doc = new SVGDocument();
        var path = (SVGPathElement)doc.CreateElement("path");
        path.PathSegList = segList;          // assign the segment list to the path
        doc.RootElement.AppendChild(path);   // add the path to the SVG root

        // 6. Save the SVG – the resulting file will show the large‑arc version.
        doc.Save("largeArcExample.svg");
    }
}
