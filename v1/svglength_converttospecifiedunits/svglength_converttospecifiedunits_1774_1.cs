using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGLength lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a length and initialise it with a string value.
        SVGLength length = new SVGLength();
        length.ValueAsString = "0.5cm";          // original value

        Console.WriteLine($"Original:  {length.ValueAsString}  (unit = {length.UnitType})");

        // 2️⃣ Convert the stored unit to millimetres.
        //    The constant SVG_LENGTHTYPE_MM is defined by the API (see the summary).
        length.ConvertToSpecifiedUnits(SVGLength.SVG_LENGTHTYPE_MM);

        // 3️⃣ Inspect the updated members.
        Console.WriteLine($"Converted: {length.ValueAsString}  (value = {length.ValueInSpecifiedUnits} mm)");
    }
}
