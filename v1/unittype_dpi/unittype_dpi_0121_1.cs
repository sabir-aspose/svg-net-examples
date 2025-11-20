using System;
using Aspose.Svg.Drawing;   // Unit, UnitType, Resolution are here

class Program
{
    static void Main()
    {
        // 1️⃣  Get the DPI unit type (just for demonstration)
        UnitType dpiUnit = UnitType.Dpi;
        Console.WriteLine($"Unit type obtained: {dpiUnit}");

        // 2️⃣  Create a Resolution expressed in dots‑per‑inch (e.g., 300 DPI)
        //      The helper method Unit.FromDotsPerInch builds the object.
        Resolution res = Unit.FromDotsPerInch(300);

        // 3️⃣  Show the created resolution
        Console.WriteLine($"Resolution value: {res.Value} {res.Unit}");
        // Output: Resolution value: 300 Dpi
    }
}
