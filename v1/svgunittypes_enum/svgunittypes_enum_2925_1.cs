using System;
using Aspose.Svg;               // Namespace that contains SVGUnitTypes

class Program
{
    static void Main()
    {
        // Choose a unit type for a hypothetical SVG resource
        SVGUnitTypes unit = SVGUnitTypes.SVG_UNIT_TYPE_USERSPACEONUSE;

        // Show the selected value
        Console.WriteLine($"Selected unit type: {unit}");

        // Typical usage – a switch that decides what to do with the value
        switch (unit)
        {
            case SVGUnitTypes.SVG_UNIT_TYPE_USERSPACEONUSE:
                Console.WriteLine("Lengths will be interpreted in the document's user space.");
                break;

            case SVGUnitTypes.SVG_UNIT_TYPE_OBJECTBOUNDINGBOX:
                Console.WriteLine("Lengths will be relative to the object's bounding box.");
                break;

            default:
                Console.WriteLine("Invalid or unknown unit type.");
                break;
        }
    }
}
