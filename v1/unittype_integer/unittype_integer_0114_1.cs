using System;
using Aspose.Svg.Drawing;          // UnitType lives in this namespace

class Program
{
    static void Main()
    {
        // 1. Get the Integer unit type
        UnitType intUnit = UnitType.Integer;

        // 2. Write its default string representation (calls ToString())
        Console.WriteLine("UnitType.Integer as string: " + intUnit);

        // 3. Explicitly cast it to string – the class defines an explicit operator
        string unitAsString = (string)intUnit;
        Console.WriteLine("Explicit cast result: " + unitAsString);

        // 4. (Optional) Use the unit with a Numeric value.
        //    Suppose we have a Numeric value of 42 (the actual Numeric implementation
        //    is part of Aspose.SVG; here we just illustrate the API usage).
        //    Numeric.GetValue(UnitType) returns the value converted to the requested unit.
        //    Numeric numeric = new Numeric(42);          // <-- not shown in docs
        //    double asInteger = numeric.GetValue(UnitType.Integer);
        //    Console.WriteLine($"Numeric value as Integer unit: {asInteger}");
    }
}
