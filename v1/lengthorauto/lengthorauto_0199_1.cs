using System;
using Aspose.Svg.Drawing;   // Length, LengthOrAuto, Unit

class Program
{
    static void Main()
    {
        // 1. Create a LengthOrAuto that is initially 'auto'
        LengthOrAuto size = new LengthOrAuto();
        Console.WriteLine($"size.IsAuto = {size.IsAuto}  // {size}");

        // 2. Create a concrete Length (2 inches) using the Unit helper
        Length twoInches = Unit.FromInches(2.0);

        // 3. Assign the Length to the container (implicit conversion works)
        size = twoInches;               // same as: size = new LengthOrAuto(twoInches);
        Console.WriteLine($"size.IsAuto = {size.IsAuto}  // {size}");

        // 4. Change back to 'auto' if needed
        size.SetAuto();
        Console.WriteLine($"size.IsAuto = {size.IsAuto}  // {size}");
    }
}
