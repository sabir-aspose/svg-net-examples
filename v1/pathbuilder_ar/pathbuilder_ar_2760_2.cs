using System;
using Aspose.Svg.Builder;   // PathBuilder lives in this namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new builder
        var builder = new PathBuilder();

        // 2️⃣ Move to the start point (10,10)
        builder.M(10, 10);

        // 3️⃣ Add a relative elliptical‑arc:
        //    rx = 30, ry = 20, rotation = 0°
        //    largeArcFlag = false, sweepFlag = true
        //    end point is 60 units to the right, 0 units down (relative)
        builder.Ar(30, 20, 0, false, true, 60, 0);

        // 4️⃣ Close the path
        builder.Z();

        // 5️⃣ Get the SVG path‑data string
        string pathData = builder.Build();

        Console.WriteLine("d attribute = \"" + pathData + "\"");
        // Output: d attribute = "M10 10 a30 20 0 0 1 60 0 Z"
    }
}
