using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGAnimatedNumber

class Program
{
    static void Main()
    {
        // Create an SVGAnimatedNumber and set its base (static) value.
        SVGAnimatedNumber animatedNumber = new SVGAnimatedNumber();
        animatedNumber.BaseVal = 5.0f;               // e.g., stroke-width = 5

        // Read the base value.
        Console.WriteLine($"Base value : {animatedNumber.BaseVal}");

        // The animated value is the same as the base value when no animation is active.
        Console.WriteLine($"Animated value (initial) : {animatedNumber.AnimVal}");

        // Simulate a change of the static value.
        animatedNumber.BaseVal = 12.5f;
        Console.WriteLine($"Base value after change : {animatedNumber.BaseVal}");

        // ToString() gives a string representation of the object.
        Console.WriteLine($"Object as string : {animatedNumber}");

        // Clean up unmanaged resources.
        animatedNumber.Dispose();
    }
}
