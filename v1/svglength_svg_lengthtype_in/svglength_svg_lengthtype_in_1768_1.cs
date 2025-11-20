using System;
using Aspose.Svg.DataTypes;   // contains SVGLength and the unit‑type constants

class Program
{
    static void Main()
    {
        // 1. Show the numeric value of the constant (for debugging / logging)
        ushort inchUnit = SVGLength.SVG_LENGTHTYPE_IN;
        Console.WriteLine($"SVGLength.SVG_LENGTHTYPE_IN = {inchUnit}");

        // 2. Create an SVGLength that represents “2.5 in”
        SVGLength length = new SVGLength();
        length.Value = 2.5;                 // numeric part of the length
        length.UnitType = SVGLength.SVG_LENGTHTYPE_IN; // tell the object the unit is inches

        // 3. Use the length – for example, write it to the console
        Console.WriteLine($"Length = {length.Value}{GetUnitSuffix(length.UnitType)}");
    }

    // Helper that converts the unit‑type constant to its textual suffix.
    static string GetUnitSuffix(ushort unitType)
    {
        return unitType switch
        {
            SVGLength.SVG_LENGTHTYPE_IN => "in",
            SVGLength.SVG_LENGTHTYPE_MM => "mm",
            SVGLength.SVG_LENGTHTYPE_CM => "cm",
            SVGLength.SVG_LENGTHTYPE_PT => "pt",
            SVGLength.SVG_LENGTHTYPE_PX => "px",
            SVGLength.SVG_LENGTHTYPE_PERCENTAGE => "%",
            _ => string.Empty,
        };
    }
}
