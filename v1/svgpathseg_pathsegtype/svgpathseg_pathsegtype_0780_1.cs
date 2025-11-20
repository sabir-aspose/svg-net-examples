using System;
using Aspose.Svg;               // Core SVG types
using Aspose.Svg.Paths;        // Path‑segment classes

class Program
{
    static void Main()
    {
        // 1️⃣ Create an absolute lineto segment (command “L”)
        var lineSeg = new SVGPathSegLinetoAbs
        {
            X = 150,   // end‑point X
            Y = 80    // end‑point Y
        };

        // 2️⃣ Retrieve the type information
        ushort numericType   = lineSeg.PathSegType;        // e.g. 4 (PATHSEG_LINETO_ABS)
        string letterType    = lineSeg.PathSegTypeAsLetter; // "L"

        // 3️⃣ Output the results
        Console.WriteLine($"Numeric type : {numericType}");
        Console.WriteLine($"Letter type  : '{letterType}'");
    }
}
