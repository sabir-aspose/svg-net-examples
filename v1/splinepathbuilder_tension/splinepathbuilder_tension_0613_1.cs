using System;
using System.Collections.Generic;
using System.Drawing;               // for PointF
using Aspose.Svg.ImageVectorization; // SplinePathBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣  Define a simple trace (the points the path must pass through)
        var trace = new List<PointF>
        {
            new PointF(10, 80),
            new PointF(30, 20),
            new PointF(60, 50),
            new PointF(90, 10)
        };

        // 2️⃣  Create a builder and set the tension.
        //    • You can pass the tension to the ctor …
        //    • … or set the property afterwards (both are shown).
        var builder = new SplinePathBuilder();   // default tension = 0.5
        builder.Tension = 0.2f;                  // looser curve

        // 3️⃣  Build the SVG path data string.
        string pathData = builder.Build(trace);

        // 4️⃣  Output the result (you could embed it into an <path> element).
        Console.WriteLine("SVG path data:");
        Console.WriteLine(pathData);
    }
}
