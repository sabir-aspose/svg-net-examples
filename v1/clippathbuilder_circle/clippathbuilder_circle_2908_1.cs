using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1️⃣ Create a ClipPathBuilder
        var clipBuilder = new ClipPathBuilder();

        // 2️⃣ Define a circle: radius = 50 px, centre at (60,60)
        clipBuilder.Circle(radius: 50, centerX: 60, centerY: 60, type: LengthType.Px);

        // 3️⃣ Build the CSS clip‑path value
        string clipPathValue = clipBuilder.Build();

        // 4️⃣ Show the result (you would normally assign this to an SVG element)
        Console.WriteLine($"clip-path: {clipPathValue};");
        // Output: clip-path: circle(50px at 60px 60px);
    }
}
