using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.Paths;           // path‑segment classes

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVGPathElement (the <path> element)
        SVGPathElement path = new SVGPathElement();

        // 2. Build a relative smooth‑cubic‑curveto segment (the "s" command)
        //    Parameters:  x  = relative X of end point
        //                 y  = relative Y of end point
        //                 x2 = relative X of the second control point
        //                 y2 = relative Y of the second control point
        SVGPathSegCurvetoCubicSmoothRel seg =
            path.CreateSVGPathSegCurvetoCubicSmoothRel(30f, 0f, 15f, -10f);

        // 3. Read the current Y value (initially 0)
        float originalY = seg.Y;               // = 0
        System.Console.WriteLine($"Original Y = {originalY}");

        // 4. Change the relative Y coordinate of the end point
        seg.Y = 20f;                            // now the end point is 20 units lower

        // 5. Verify the change
        System.Console.WriteLine($"Updated Y = {seg.Y}");

        // 6. Add the segment to the path’s segment list
        path.PathSegList.AppendItem(seg);

        // 7. (Optional) Save the SVG so you can see the result
        SVGDocument doc = new SVGDocument();
        doc.RootElement.AppendChild(path);
        doc.Save("SmoothCubicRel.svg");
    }
}
