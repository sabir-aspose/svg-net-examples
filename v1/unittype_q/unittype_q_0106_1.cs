using System;
using Aspose.Svg.Drawing;          // UnitType lives here
using Aspose.Svg;                  // basic SVG objects

class Program
{
    static void Main()
    {
        // 1. Get the string representation of the unit (explicit conversion)
        string qName = (string)UnitType.Q;
        Console.WriteLine($"Unit name: {qName}");   // prints "q"

        // 2. Create a length expressed in quarter‑millimeters.
        //    The Unit class has a constructor that accepts a value and a UnitType.
        Unit length = new Unit(12, UnitType.Q);    // 12 Q = 3 mm
        Console.WriteLine($"Length = {length.Value}{length.UnitType}");

        // 3. Use the unit when building an SVG element.
        var doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        // Width and height are set using the numeric value + the unit suffix.
        rect.SetAttribute("width",  $"{length.Value}{length.UnitType}");
        rect.SetAttribute("height", $"{length.Value}{length.UnitType}");
        rect.SetAttribute("fill", "steelblue");
        doc.RootElement.AppendChild(rect);

        // 4. Save the SVG (optional – shows that the unit is kept in the file)
        doc.Save("quarter-millimeter-rect.svg");
        Console.WriteLine("SVG saved as quarter-millimeter-rect.svg");
    }
}
