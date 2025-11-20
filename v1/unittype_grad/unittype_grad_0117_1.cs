using System;
using Aspose.Svg.Drawing;          // Unit, UnitType, LengthOrAuto

class Program
{
    static void Main()
    {
        // 1. The constant that represents “gradians”
        UnitType gradUnit = UnitType.Grad;

        // 2. Create a LengthOrAuto value of 45 grads
        //    (LengthOrAuto has a constructor that accepts a numeric value and a UnitType)
        LengthOrAuto angle = new LengthOrAuto(45, gradUnit);

        // 3. Show the stored unit type and the numeric value
        Console.WriteLine($"Value: {angle.Value}");               // 45
        Console.WriteLine($"Unit type: {angle.UnitType}");       // Grad
        Console.WriteLine($"Unit as string: {gradUnit}");       // grad
    }
}
