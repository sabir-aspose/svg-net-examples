using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // contains PathBuilder

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new PathBuilder
        var pb = new PathBuilder();

        // 2️⃣ Start the path at (10,20)
        pb.M(10, 20);

        // 3️⃣ Draw a horizontal line to x = 80 (y stays 20)
        pb.H(80);

        // 4️⃣ Close the sub‑path (optional)
        pb.Z();

        // 5️⃣ Get the SVG path data string
        string d = pb.Build();

        Console.WriteLine($"Generated path data: {d}");
        // Output: Generated path data: M10 20 H80 Z
    }
}
