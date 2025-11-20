using System;
using Aspose.Svg.DataTypes;   // SVGLength lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a length of 15 mm.
        //    The SVGLength constructor takes the numeric value and the unit‑type constant.
        SVGLength length = new SVGLength(15, SVGLength.SVG_LENGTHTYPE_MM);

        // 2️⃣ Print the length – ToString appends the unit suffix.
        Console.WriteLine(length.ToString());   // Output: 15mm

        // 3️⃣ Check the unit type using the constant.
        if (length.UnitType == SVGLength.SVG_LENGTHTYPE_MM)
        {
            Console.WriteLine("The length is expressed in millimetres.");
        }
    }
}
