using System;
using Aspose.Svg.Drawing;          // Namespace that contains Length, LengthOrAuto, Unit

class Program
{
    static void Main()
    {
        // 1️⃣ Default ctor → represents “auto”
        LengthOrAuto autoValue = new LengthOrAuto();
        Console.WriteLine($"autoValue.IsAuto = {autoValue.IsAuto}");   // True
        Console.WriteLine($"autoValue = {autoValue}");                // prints “auto”

        // 2️⃣ Create a concrete length (2 inches) and wrap it
        Length twoInches = Unit.FromInches(2.0);   // Length = 2in
        LengthOrAuto lengthValue = new LengthOrAuto(twoInches);
        // or simply: LengthOrAuto lengthValue = twoInches;   // implicit conversion

        Console.WriteLine($"lengthValue.IsAuto = {lengthValue.IsAuto}"); // False
        Console.WriteLine($"lengthValue.Length = {lengthValue.Length}"); // 2in
        Console.WriteLine($"lengthValue.UnitType = {lengthValue.UnitType}"); // Inches

        // 3️⃣ Switch back to “auto” after using a length
        lengthValue.SetAuto();
        Console.WriteLine($"After SetAuto → IsAuto = {lengthValue.IsAuto}"); // True
    }
}
