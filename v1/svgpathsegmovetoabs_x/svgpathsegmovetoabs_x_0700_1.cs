using System;
using Aspose.Svg;               // core SVG types
using Aspose.Svg.Paths;        // SVGPathSeg* classes

class Program
{
    static void Main()
    {
        // 1. Create an absolute “moveto” segment (M command)
        var moveTo = new SVGPathSegMovetoAbs();

        // 2. Set the absolute coordinates
        moveTo.X = 120.0f;   // X coordinate of the end point
        moveTo.Y = 80.0f;    // Y coordinate of the end point

        // 3. Use the segment – here we just display its data
        Console.WriteLine($"Command: {moveTo.PathSegTypeAsLetter} " +
                          $"(X = {moveTo.X}, Y = {moveTo.Y})");
    }
}
