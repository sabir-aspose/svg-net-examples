using System;
using Aspose.Svg.DataTypes;   // SVGNumber lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Create an SVGNumber instance (normally you obtain it from an element’s attribute)
        SVGNumber number = new SVGNumber();

        // 2. Assign a numeric value
        number.Value = 4.5f;               // set the attribute to 4.5

        // 3. Read the value back
        float current = number.Value;      // current == 4.5

        // 4. Use the value – here we just print it
        Console.WriteLine($"SVGNumber value = {current}");

        // 5. The ToString() overload (inherited from SVGValueType) shows the same value as a string
        Console.WriteLine("String representation: " + number.ToString());
    }
}
