using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // Create a smooth‑cubic‑absolute segment (the "S" command)
        var smoothSeg = new SVGPathSegCurvetoCubicSmoothAbs
        {
            // Set the other required coordinates first
            X  = 200f,   // absolute X of the end point
            Y  = 150f,   // <-- absolute Y of the end point (the property we are interested in)
            X2 = 180f,   // absolute X of the second control point
            Y2 = 130f    // absolute Y of the second control point
        };

        // Read the current Y coordinate
        float originalY = smoothSeg.Y;
        Console.WriteLine($"Original Y = {originalY}");

        // Change the Y coordinate – this moves the end point vertically
        smoothSeg.Y = 220f;
        Console.WriteLine($"New Y = {smoothSeg.Y}");

        // (Optional) Show how the segment could be added to a path’s segment list
        var segList = new SVGPathSegList(new SVGPathSeg[] { smoothSeg });
        // The list can later be assigned to an SVGPathElement’s “d” attribute.
    }
}
