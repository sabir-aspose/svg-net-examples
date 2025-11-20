using System;
using Aspose.Svg.Builder;   // contains TransformBuilder

class Program
{
    static void Main()
    {
        // Create a new builder
        var builder = new TransformBuilder();

        // Add a matrix transform:
        //  a = 1   (scale X)
        //  b = 0   (skew Y)
        //  c = 0   (skew X)
        //  d = 1   (scale Y)
        //  e = 50  (translate X)
        //  f = 30  (translate Y)
        builder.Matrix(1, 0, 0, 1, 50, 30);

        // Build the transform attribute string
        string transformAttr = builder.Build();

        Console.WriteLine($"transform=\"{transformAttr}\"");
        // Output: transform="matrix(1 0 0 1 50 30)"
    }
}
