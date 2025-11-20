using System;
using Aspose.Svg.Drawing;   // Namespace that contains LengthOrAuto, Length, Unit

class Program
{
    static void Main()
    {
        // 1. Create a LengthOrAuto with an explicit length (10 pixels)
        Length length = Unit.FromInches(0.104166);   // ≈10 px (96 dpi)
        LengthOrAuto lo = new LengthOrAuto(length);

        Console.WriteLine($"Initially IsAuto = {lo.IsAuto}, Length = {lo.Length}");

        // 2. Switch the container back to the 'auto' state
        lo.SetAuto();

        // 3. Verify that it is now 'auto'
        Console.WriteLine($"After SetAuto() IsAuto = {lo.IsAuto}");
        // lo.Length is undefined when IsAuto == true, so we don't access it.
    }
}
