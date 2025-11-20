using System;
using Aspose.Svg;                 // Core SVG types
using Aspose.Svg.Builder;        // PathBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new PathBuilder
        var builder = new PathBuilder();

        // 2️⃣ Start a sub‑path at (10,20)
        builder.Mr(10, 20)          // relative move – same as "m10,20"
               .Hr(50)              // draw a horizontal line 50 units to the right – "h50"
               .Hr(-20)             // draw another horizontal line 20 units to the left – "h-20"
               .Z();                // close the path – "z"

        // 3️⃣ Get the final path‑data string
        string pathData = builder.Build();

        // 4️⃣ Use the path data in an SVG document (optional, just for illustration)
        var doc = new SvgDocument();
        var path = new SvgPath { D = pathData };
        doc.Root.AppendChild(path);

        // 5️⃣ Output the generated path data
        Console.WriteLine("Generated SVG path data:");
        Console.WriteLine(pathData);
        // Result: "m10,20h50h-20z"
    }
}
