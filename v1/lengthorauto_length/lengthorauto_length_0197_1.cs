using System;
using Aspose.Svg.Drawing;          // Length, LengthOrAuto, Unit

class Program
{
    static void Main()
    {
        // 1. Create a concrete length – 2 inches.
        Length twoInches = Unit.FromInches(2.0);

        // 2. Wrap it in LengthOrAuto (implicit conversion works).
        LengthOrAuto size = twoInches;          // now IsAuto == false

        // 3. Read the stored length.
        Console.WriteLine($"Initial length: {size.Length}");   // 2in

        // 4. Change the length to 5 centimeters.
        size.Length = Unit.FromCentimeters(5.0);

        Console.WriteLine($"Updated length: {size.Length}");   // 5cm

        // 5. Switch back to 'auto' state.
        size.SetAuto();
        Console.WriteLine($"IsAuto after SetAuto(): {size.IsAuto}");
    }
}
