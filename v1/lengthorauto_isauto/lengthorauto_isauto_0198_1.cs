using System;
using Aspose.Svg.Drawing;   // LengthOrAuto, Length, Unit

class Program
{
    static void Main()
    {
        // 1️⃣ Instance created with the default ctor → state is “auto”
        LengthOrAuto autoValue = new LengthOrAuto();
        Console.WriteLine($"autoValue.IsAuto = {autoValue.IsAuto}");   // true

        // 2️⃣ Instance created from a concrete length (10 inches)
        Length length = Unit.FromInches(10);          // creates a Length object
        LengthOrAuto fixedValue = new LengthOrAuto(length);
        Console.WriteLine($"fixedValue.IsAuto = {fixedValue.IsAuto}"); // false

        // 3️⃣ Access the stored length when it is not auto
        if (!fixedValue.IsAuto)
        {
            Console.WriteLine($"Stored length = {fixedValue.Length}");
        }
    }
}
