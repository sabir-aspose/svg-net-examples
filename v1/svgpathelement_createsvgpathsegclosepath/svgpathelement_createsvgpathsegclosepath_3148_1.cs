using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Paths;

class ClosePathDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Create a <path> element that will hold the geometry.
        var path = (SVGPathElement)doc.CreateElement("path");

        // 3. Build a few ordinary line‑to segments (absolute coordinates).
        SVGPathSegLinetoAbs line1 = path.CreateSVGPathSegLinetoAbs(150, 0);
        SVGPathSegLinetoAbs line2 = path.CreateSVGPathSegLinetoAbs(150, 150);
        SVGPathSegLinetoAbs line3 = path.CreateSVGPathSegLinetoAbs(0, 150);

        // 4. Create the close‑path segment (the “z” command).
        SVGPathSegClosePath closeSeg = path.CreateSVGPathSegClosePath();

        // 5. Put all segments into a list.
        var segList = new SVGPathSegList(new SVGPathSeg[]
        {
            line1, line2, line3, closeSeg
        });

        // 6. Assign the list to the path element.
        //    The AnimatedPathSegList property reflects the current “d” attribute.
        //    Setting it replaces the path data with the new segment list.
        path.AnimatedPathSegList = segList;

        // 7. Add the path to the document and save.
        doc.RootElement.AppendChild(path);
        doc.Save("ClosePathExample.svg");
    }
}
