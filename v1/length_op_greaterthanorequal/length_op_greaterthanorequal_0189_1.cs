using System;
using Aspose.Svg.Drawing;   // Length lives in this namespace

class Program
{
    static void Main()
    {
        // Create two Length values (value, unit). 
        // The exact constructor signature may differ – use the one provided by the library.
        Length lenA = new Length(150, LengthUnit.Pixel);   // 150 px
        Length lenB = new Length(100, LengthUnit.Pixel);   // 100 px

        // Use the >= operator (internally calls Length.op_GreaterThanOrEqual)
        bool result = lenA >= lenB;

        Console.WriteLine($"{lenA} >= {lenB}  →  {result}");
        // Expected output: 150px >= 100px  →  True
    }
}
