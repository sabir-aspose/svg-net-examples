using System;
using Aspose.Svg.Drawing;          // contains Length, LengthOrAuto, Unit

class Program
{
    static void Main()
    {
        // 1. Create a Length – 2 inches in this case
        Length len = Unit.FromInches(2.0);

        // 2. Implicitly convert Length → LengthOrAuto
        LengthOrAuto loa = len;          // op_Implicit is called here

        // 3. Show the stored value
        Console.WriteLine($"IsAuto = {loa.IsAuto}");
        Console.WriteLine($"Length = {loa.Length}");
        Console.WriteLine($"String form = {loa}");
    }
}
