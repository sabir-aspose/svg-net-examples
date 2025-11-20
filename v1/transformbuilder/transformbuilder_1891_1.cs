using System;
using Aspose.Svg;               // core Aspose.SVG namespace
using Aspose.Svg.Builder;      // TransformBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a new builder
        var builder = new TransformBuilder();

        // 2️⃣ Add the desired transforms (fluent chaining)
        builder
            .Translate(10, 20)          // move 10 units right, 20 units down
            .Rotate(45, 0, 0)           // rotate 45° around the origin
            .Scale(2, 2)                // double size in both directions
            .SkewX(10)                  // skew 10° along the X‑axis
            .Matrix(1, 0, 0, 1, 5, 5);  // an additional matrix transform

        // 3️⃣ Produce the final attribute string
        string transformAttribute = builder.Build();

        // 4️⃣ Use the string – here we just print it
        Console.WriteLine($"transform=\"{transformAttribute}\"");
        // Example output:
        // transform="translate(10 20) rotate(45) scale(2 2) skewX(10) matrix(1 0 0 1 5 5)"
    }
}
