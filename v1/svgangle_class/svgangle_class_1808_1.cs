using System;
using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.DataTypes;       // SVGAngle and its constants

class Program
{
    static void Main()
    {
        // 1. Obtain an SVGSVGElement (the <svg> root). 
        //    In a real scenario you would load or create an SVGDocument.
        //    Here we just create a dummy element for demonstration.
        SVGDocument doc = new SVGDocument();          // (document creation)
        SVGSVGElement svgRoot = doc.RootElement;      // the <svg> element

        // 2. Create a standalone SVGAngle object.
        SVGAngle angle = svgRoot.CreateSVGAngle();

        // 3. Work with the angle.
        //    a) Set the value in degrees (default unit type becomes degrees).
        angle.Value = 45f;                     // 45°
        Console.WriteLine($"Value (deg) = {angle.Value}");          // 45
        Console.WriteLine($"UnitType   = {angle.UnitType}");        // SVG_ANGLETYPE_DEG

        //    b) Change the unit to radians by assigning a string.
        angle.ValueAsString = "0.785rad";      // ≈45°
        Console.WriteLine($"Value (rad) = {angle.ValueInSpecifiedUnits}"); // 0.785
        Console.WriteLine($"UnitType   = {angle.UnitType}");                // SVG_ANGLETYPE_RAD

        //    c) Or set the value directly in the current unit.
        angle.ValueInSpecifiedUnits = 1.0f;    // 1 rad
        Console.WriteLine($"As string = {angle.ValueAsString}"); // "1rad"

        // 4. Use ToString() for a quick textual representation.
        Console.WriteLine($"Angle = {angle}");
    }
}
