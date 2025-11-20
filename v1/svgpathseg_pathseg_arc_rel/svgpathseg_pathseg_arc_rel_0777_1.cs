using System;
using Aspose.Svg;
using Aspose.Svg.Paths;          // contains SVGPathSeg and its derived classes

class Program
{
    static void Main()
    {
        // Create a relative‑arc segment (the concrete class exists in the library)
        SVGPathSegArcRel arcSeg = new SVGPathSegArcRel();

        // The segment type is the constant that identifies a relative arc command
        bool isArcRel = arcSeg.PathSegType == SVGPathSeg.PATHSEG_ARC_REL;

        // The one‑character SVG command letter for this segment
        string commandLetter = arcSeg.PathSegTypeAsLetter;   // should be "a"

        Console.WriteLine($"PathSegType == PATHSEG_ARC_REL ? {isArcRel}");
        Console.WriteLine($"PathSegTypeAsLetter = \"{commandLetter}\"");
    }
}
