using System;
using Aspose.Svg;               // Core namespace
using Aspose.Svg.Builder;      // Contains LengthType

class Program
{
    static void Main()
    {
        // 1. Width expressed as a plain number (no unit)
        double widthNumber = 120;                 // numeric value
        LengthType typeNumber = LengthType.Number; // unit = none

        // 2. Width expressed as a percentage of the viewport
        double widthPct = 50;                      // 50%
        LengthType typePct = LengthType.Percentage;

        // 3. Width expressed in pixels
        double widthPx = 200;
        LengthType typePx = LengthType.Px;

        // Output the three representations – in a real scenario you would
        // pass the value + LengthType to a builder method that creates an SVG
        // attribute (e.g., SetWidth(width, type)).
        Console.WriteLine($"Number   : {widthNumber}{EnumToSuffix(typeNumber)}");
        Console.WriteLine($"Percent  : {widthPct}{EnumToSuffix(typePct)}");
        Console.WriteLine($"Pixels   : {widthPx}{EnumToSuffix(typePx)}");
    }

    // Helper that converts a LengthType into the textual suffix used in SVG.
    static string EnumToSuffix(LengthType lt) => lt switch
    {
        LengthType.Number     => "",          // no suffix
        LengthType.Percentage => "%",         // percent sign
        LengthType.Px         => "px",
        LengthType.Cm         => "cm",
        LengthType.Mm         => "mm",
        LengthType.In         => "in",
        LengthType.Ems        => "em",
        LengthType.Exs        => "ex",
        LengthType.Pt         => "pt",
        _                     => ""           // fallback
    };
}
