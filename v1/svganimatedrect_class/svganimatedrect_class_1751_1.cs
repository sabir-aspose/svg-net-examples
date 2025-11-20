using System;
using Aspose.Svg.DataTypes;   // SVGAnimatedRect lives in this namespace

class Program
{
    static void Main()
    {
        // Create an SVGAnimatedRect instance (default constructor is available)
        SVGAnimatedRect animatedRect = new SVGAnimatedRect();

        // Get a string that describes the rectangle
        string description = animatedRect.ToString();

        Console.WriteLine("SVGAnimatedRect: " + description);
    }
}
