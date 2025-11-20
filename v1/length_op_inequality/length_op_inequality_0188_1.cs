using System;
using Aspose.Svg.Drawing;   // Length lives in this namespace
using Aspose.Svg;           // Needed for loading an SVG (optional)

class Program
{
    static void Main()
    {
        // Example: obtain two Length values from an SVG document.
        // Here we create them manually for the demo – in real code they
        // would come from element attributes such as width, height, etc.
        Length lengthA = new Length(100, LengthUnit.Pixel);   // 100 px
        Length lengthB = new Length(150, LengthUnit.Pixel);   // 150 px

        // Use the inequality operator (calls Length.op_Inequality internally)
        bool notEqual = lengthA != lengthB;

        Console.WriteLine($"lengthA != lengthB  →  {notEqual}");
        // Output: lengthA != lengthB  →  True
    }
}
