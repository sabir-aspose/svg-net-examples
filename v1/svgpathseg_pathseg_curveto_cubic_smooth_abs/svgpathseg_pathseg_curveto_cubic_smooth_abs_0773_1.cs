using System;
using Aspose.Svg;
using Aspose.Svg.Paths;   // contains SVGPathSeg

class Program
{
    static void Main()
    {
        // The numeric value of the constant (for illustration)
        ushort smoothCubicAbs = SVGPathSeg.PATHSEG_CURVETO_CUBIC_SMOOTH_ABS;

        Console.WriteLine("Constant value for 'S' (absolute smooth cubic curveto): " +
                          smoothCubicAbs);

        // Typical usage: when you have a path segment (e.g. from a PathSegList)
        // you would compare its type with the constant.
        // Example placeholder (the actual segment object comes from Aspose.SVG's API):
        // SVGPathSeg segment = ...;
        // if (segment.PathSegType == SVGPathSeg.PATHSEG_CURVETO_CUBIC_SMOOTH_ABS)
        // {
        //     Console.WriteLine("Found an absolute smooth cubic curveto segment.");
        // }
    }
}
