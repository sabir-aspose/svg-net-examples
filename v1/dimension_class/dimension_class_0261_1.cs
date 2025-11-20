using System;
using Aspose.Svg.Drawing;          // Dimension, Length, Unit, UnitType

class Program
{
    static void Main()
    {
        // Create two Length objects – one in inches, one in centimeters
        Length lenIn = Unit.FromInches(2.5);          // 2.5 in
        Length lenCm = Unit.FromCentimeters(6.35);   // ≈6.35 cm (2.5 in)

        // Dimension members are available because Length derives from Dimension
        Console.WriteLine($"lenIn  : {lenIn}  (Unit = {lenIn.UnitType})");
        Console.WriteLine($"lenCm  : {lenCm}  (Unit = {lenCm.UnitType})");

        // Compare the two dimensions (they represent the same physical size)
        int cmp = lenIn.CompareTo(lenCm);
        Console.WriteLine($"Comparison result: {cmp} (0 = equal)");

        // Get the numeric value in a different unit
        double valueInPoints = lenIn.GetValue(UnitType.In);
        Console.WriteLine($"lenIn in inches = {valueInPoints}");
    }
}
