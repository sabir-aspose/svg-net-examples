using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Paths;           // SVGPathSeg* classes

class Program
{
    static void Main()
    {
        // 1. Create a stand‑alone relative moveto segment (m 30 40)
        SVGPathSegMovetoRel move = 
            new SVGPathElement().CreateSVGPathSegMovetoRel(30f, 40f);

        // 2. The segment can be inspected or modified
        Console.WriteLine($"Type letter : {move.PathSegTypeAsLetter}"); // prints "m"
        Console.WriteLine($"Relative X  : {move.X}");
        Console.WriteLine($"Relative Y  : {move.Y}");

        // 3. Change the coordinates if needed
        move.X = 50f;
        move.Y = 60f;

        // 4. (Optional) Add the segment to a path element’s segment list.
        //    The path element already exists in a real document – here we only
        //    demonstrate the creation of the segment itself.
        //    Example:
        //    SVGPathElement path = new SVGPathElement();
        //    path.PathSegList.AppendItem(move);

        // 5. Release unmanaged resources
        move.Dispose();
    }
}
