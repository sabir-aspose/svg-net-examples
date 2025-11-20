using System;
using Aspose.Svg.Drawing;          // Length lives in this namespace

class Program
{
    static void Main()
    {
        // In a real scenario the Length objects are usually obtained from an SVG document,
        // e.g., from the Width/Height attributes of an element.
        // Here we create two Length instances for demonstration purposes.
        Length lengthA = new Length(150, UnitType.Pixel);   // 150 px
        Length lengthB = new Length(200, UnitType.Pixel);   // 200 px

        // Use the <= operator (internally calls Length.op_LessThanOrEqual)
        bool isLessOrEqual = lengthA <= lengthB;

        Console.WriteLine($"Is {lengthA} <= {lengthB} ? {isLessOrEqual}");
        // Output: Is 150px <= 200px ? True
    }
}
