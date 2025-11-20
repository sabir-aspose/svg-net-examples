using System;
using Aspose.Svg;                 // Core SVG API
using Aspose.Svg.Paths;          // Path‑segment types

class ClosePathDemo
{
    static void Main()
    {
        // 1. Create a new empty SVG document
        var doc = new SVGDocument();

        // 2. Add a <path> element to the document
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build a segment list: move → line → close‑path
        var segList = new SVGPathSegList();

        //   a) Move to (10,10)
        var move = path.CreateSVGPathSegMovetoRel(10, 10);
        segList.Add(move);

        //   b) Line to (80,0) – absolute coordinates
        var line = path.CreateSVGPathSegLinetoAbs(80, 0);
        segList.Add(line);

        //   c) Close the sub‑path (z)
        var close = path.CreateSVGPathSegClosePath();   // ← the element we are interested in
        segList.Add(close);

        // 4. Assign the segment list to the <path> element
        path.PathSegList = segList;

        // 5. Save the SVG (optional – just to see the result)
        doc.Save("ClosePathDemo.svg");
    }
}
