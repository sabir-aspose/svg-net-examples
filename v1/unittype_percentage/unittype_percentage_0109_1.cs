using System;
using Aspose.Svg.Drawing;          // Unit, UnitType

class Program
{
    static void Main()
    {
        // 1. Create a Unit that represents “75%”.
        //    The constructor that accepts a value and a UnitType exists in the library.
        Unit percentValue = new Unit(75, UnitType.Percentage);

        // 2. Check the unit type.
        bool isPercentage = percentValue.UnitType == UnitType.Percentage;

        // 3. Output the information.
        Console.WriteLine($"Value: {percentValue.Value}");          // 75
        Console.WriteLine($"Is Percentage? {isPercentage}");      // True
        Console.WriteLine($"Unit type: {percentValue.UnitType}"); // Percentage
    }
}
