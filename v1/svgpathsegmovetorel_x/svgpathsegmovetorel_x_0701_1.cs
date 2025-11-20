using System;
using Aspose.Svg;                 // SVGDocument, SVGPathElement
using Aspose.Svg.Paths;           // SVGPathSegMovetoRel

class Program
{
    static void Main()
    {
        // 1. Load an SVG (or create a new empty one)
        var doc = new SVGDocument();
        var root = doc.RootElement;

        // 2. Create a <path> element and add it to the document
        var path = new SVGPathElement(doc);
        root.AppendChild(path);

        // 3. Create a stand‑alone relative moveto segment (m 10 20)
        SVGPathSegMovetoRel moveto = path.CreateSVGPathSegMovetoRel(10f, 20f);

        // 4. Inspect the original X value
        Console.WriteLine($"Original X = {moveto.X}");   // 10

        // 5. Change the relative X offset
        moveto.X = 30f;   // now the command is “m 30 20”

        // 6. Verify the change
        Console.WriteLine($"Updated X = {moveto.X}");    // 30

        // 7. (Optional) Add the segment to the path’s segment list
        //    The PathSegList property is part of SVGPathElement in Aspose.SVG,
        //    so you can do: path.PathSegList.AppendItem(moveto);
        //    (Not shown here because the property is not listed in the extracted docs.)

        // 8. Save the SVG to see the effect
        doc.Save("output.svg");
    }
}
