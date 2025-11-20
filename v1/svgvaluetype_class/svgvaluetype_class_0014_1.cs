using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGNumber, SVGValueType, etc.

class Program
{
    static void Main()
    {
        // 1. Create a concrete SVG value (SVGNumber derives from SVGValueType)
        using (SVGNumber number = new SVGNumber())
        {
            // 2. Set the numeric value
            number.Value = 42.5;

            // 3. Up‑cast to the abstract base type
            SVGValueType baseValue = number;

            // 4. Use the base‑class members
            var platformType = baseValue.GetPlatformType();   // just demonstrates the call
            Console.WriteLine($"Platform type: {platformType}");

            // 5. Show the stored value (via the concrete class)
            Console.WriteLine($"SVGNumber value = {number.Value}");
        }   // Dispose() is called automatically because of the using block
    }
}
