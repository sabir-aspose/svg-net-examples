using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Paths;
using Aspose.Svg.Builder;

class ClosePathDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Create a <path> element
        var path = (SVGPathElement)doc.CreateElement("path");
        doc.RootElement.AppendChild(path);

        // 3. Build the path data: move to (10,10), line to (100,10), line to (55,80), close
        var builder = new PathBuilder();
        builder.M(10, 10)      // MoveTo
               .L(100, 10)    // LineTo
               .L(55, 80)     // LineTo
               .Z();          // <-- inserts the close‑path (z) command

        // Assign the generated path data to the <path> element
        path.SetAttribute("d", builder.ToString());

        // 4. Verify the last segment is a close‑path segment
        SVGPathSeg lastSeg = path.PathSegList[path.PathSegList.Count - 1];
        if (lastSeg.PathSegType == SVGPathSeg.PATHSEG_CLOSEPATH)
        {
            Console.WriteLine("The path ends with a ClosePath segment (z).");
        }

        // (Optional) Save the SVG to see the result
        doc.Save("triangle.svg");
    }
}
