using System;
using Aspose.Svg;                // Core SVG types
using Aspose.Svg.Builder;       // PathBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a PathBuilder and start a new sub‑path at (20,30)
        var pb = new PathBuilder()
                     .M(20, 30)   // MoveTo absolute
                     .V(80)       // Vertical line to y = 80 (x stays 20)
                     .V(10);      // Another vertical line to y = 10

        // 2️⃣ Get the SVG path data string
        string pathData = pb.Build();

        // 3️⃣ Use the data in an actual SVG element (optional, just for demo)
        var doc = new SvgDocument();
        var path = new SvgPath { D = pathData };
        doc.Root.AppendChild(path);

        // 4️⃣ Output the generated “d” attribute
        Console.WriteLine($"Path data: {pathData}");
        // Result:  M20,30V80V10
    }
}
