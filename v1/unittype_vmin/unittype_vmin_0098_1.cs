using System;
using Aspose.Svg.Drawing;          // contains Unit, UnitType, Dimension, etc.

class Program
{
    static void Main()
    {
        // 1. The unit‑type we want to use – Vmin (1% of the smaller viewport side)
        UnitType vmin = UnitType.Vmin;

        // 2. Create a Unit that represents "10 vmin"
        //    The Unit constructor (value, unitType) is part of the Aspose.SVG API.
        Unit tenVmin = new Unit(10, vmin);

        // 3. Show the unit type and the full textual representation
        Console.WriteLine($"Unit type : {tenVmin.UnitType}");   // -> vmin
        Console.WriteLine($"Full value: {tenVmin}");           // -> 10vmin

        // 4. (Optional) Use the Unit on an SVG element.
        //    For illustration only – actual SVG creation is omitted.
        //    e.g., someSvgElement.SetAttribute("width", tenVmin);
    }
}
