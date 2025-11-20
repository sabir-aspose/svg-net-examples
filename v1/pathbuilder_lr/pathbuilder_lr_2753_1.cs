using System;
using Aspose.Svg.Builder;   // PathBuilder lives in this namespace

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new builder
        var builder = new PathBuilder();

        // 2️⃣ Move to the start point (absolute)
        builder.M(50, 50);          // M 50 50

        // 3️⃣ Draw a line 100 px to the right and 0 px down (relative)
        builder.Lr(100, 0);         // l 100 0

        // 4️⃣ Draw a line 0 px to the right and 100 px down (relative)
        builder.Lr(0, 100);         // l 0 100

        // 5️⃣ Close the shape (creates a line back to the start point)
        builder.Z();                // Z

        // 6️⃣ Get the final SVG path data string
        string pathData = builder.Build();

        Console.WriteLine("Generated path data:");
        Console.WriteLine(pathData);
        // Output: M 50 50 l 100 0 l 0 100 Z
    }
}
