using System;
using Aspose.Svg;                 // core Aspose.SVG namespace
using Aspose.Svg.Builder;        // contains TransformBuilder

class Program
{
    static void Main()
    {
        // Create a builder and compose a transform:
        var transform = new TransformBuilder()
                            .Translate(30, 20)          // move 30px right, 20px down
                            .Rotate(45, 0, 0)           // rotate 45° around (0,0)
                            .Scale(2, 1.5)              // stretch X by 2, Y by 1.5
                            .SkewX(10)                  // skew X by 10°
                            .Build();                   // get the final string

        Console.WriteLine("SVG transform attribute:");
        Console.WriteLine(transform);
        // Output:
        // SVG transform attribute:
        // translate(30,20) rotate(45) scale(2,1.5) skewX(10)
    }
}
