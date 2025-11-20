using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new PathBuilder.
        var builder = new PathBuilder();

        // 2️⃣ Move to the start point (10,10).
        builder.M(10, 10);

        // 3️⃣ Add an elliptical‑arc segment:
        //    rx = 30, ry = 20, rotation = 0°
        //    largeArcFlag = false (use the smaller arc)
        //    sweepFlag = true (clockwise)
        //    end point = (80,80)
        builder.A(30, 20, 0, false, true, 80, 80);

        // 4️⃣ Close the path (optional).
        builder.Z();

        // 5️⃣ Get the final SVG path‑data string.
        string pathData = builder.Build();

        Console.WriteLine("Generated path data:");
        Console.WriteLine(pathData);
        // Output: M 10 10 A 30 20 0 0 1 80 80 Z
    }
}
