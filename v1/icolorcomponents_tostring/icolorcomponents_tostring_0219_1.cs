using System;
using Aspose.Svg.Drawing;          // IColorComponents, Color, etc.

class Program
{
    static void Main()
    {
        // Create a colour (red = 120, green = 200, blue = 80, alpha = 180)
        // The Color class implements IColorComponents, so we can use it directly.
        Color myColor = new Color(120, 200, 80, 180);

        // Cast to the IColorComponents interface
        IColorComponents comps = myColor;

        // 1. Include alpha, show values as decimals, no rounding needed (digits = 0)
        string decimalWithAlpha = comps.ToString(includeAlpha: true,
                                                 asDecimal: true,
                                                 digits: 0);
        Console.WriteLine("Decimal (with alpha): " + decimalWithAlpha);
        // Example output: "rgba(120,200,80,180)"

        // 2. Omit alpha, show values as percentages, round to 2 decimal places
        string percentNoAlpha = comps.ToString(includeAlpha: false,
                                               asDecimal: false,
                                               digits: 2);
        Console.WriteLine("Percent (no alpha): " + percentNoAlpha);
        // Example output: "rgb(47.06%,78.43%,31.37%)"
    }
}
