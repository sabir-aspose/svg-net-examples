using System;
using Aspose.Svg;
using Aspose.Svg.Paths;

class Program
{
    static void Main()
    {
        // Create a simple absolute lineto segment (L 100 50)
        SVGPathSegLinetoAbs line = new SVGPathSegLinetoAbs
        {
            X = 100,
            Y = 50
        };

        // The one‑character command that represents this segment
        string command = line.PathSegTypeAsLetter;   // → "L"

        Console.WriteLine($"Segment type letter: {command}");
        Console.WriteLine($"Coordinates: ({line.X}, {line.Y})");
    }
}
