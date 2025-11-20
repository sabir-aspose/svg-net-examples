using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;          // SVGLength, SVGAnimatedLength, etc.

class Program
{
    static void Main()
    {
        // Create an SVGLength instance (default constructor is available in the library)
        SVGLength length = new SVGLength();

        // Suppose we could not determine the unit – we mark it as UNKNOWN
        // (the actual property name for the unit type is `UnitType` in the library)
        length.UnitType = SVGLength.SVG_LENGTHTYPE_UNKNOWN;

        // Output the length – SVGAnimatedLength overrides ToString()
        SVGAnimatedLength animated = new SVGAnimatedLength(length);
        Console.WriteLine($"Length type: {animated.UnitType}");
        Console.WriteLine($"String representation: {animated.ToString()}");
    }
}
