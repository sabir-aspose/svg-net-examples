using System;
using Aspose.Svg.Builder;   // contains SVGBuilderExtensions
using Aspose.Svg;           // for LengthType enum

class Program
{
    static void Main()
    {
        // 1. Prepare the raw numeric values
        double[] dashLengths = { 5, 10, 3, 8 };

        // 2. Choose the unit you want – here we use pixels
        LengthType unit = LengthType.Px;   // “px” unit

        // 3. Convert the array to the SVG length string
        string formatted = SVGBuilderExtensions.FormatSvgLengths(dashLengths, unit);

        // 4. Use the result – for example, assign it to a stroke‑dasharray attribute
        Console.WriteLine($"stroke-dasharray=\"{formatted}\"");
        // Output: stroke-dasharray="5px 10px 3px 8px"
    }
}
