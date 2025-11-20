using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGAngle

class Program
{
    static void Main()
    {
        // Create an SVGAngle and set its value to 45 degrees
        SVGAngle angle = new SVGAngle();
        angle.NewValueSpecifiedUnits(SVGAngle.SVG_ANGLETYPE_DEG, 45.0);

        // Get the textual representation
        string angleText = angle.ToString();

        // Output
        Console.WriteLine($"The angle is: {angleText}");
        // Expected output: The angle is: 45deg
    }
}
