using System;
using Aspose.Svg.Drawing;          // Unit, Length, etc.

class Program
{
    static void Main()
    {
        // Create two length units – both 5 cm
        Length lenA = Unit.FromCentimeters(5);
        Length lenB = Unit.FromCentimeters(5);

        // Compare them with Unit.Equals
        bool areEqual = lenA.Equals(lenB);   // calls Unit.Equals(Unit)

        Console.WriteLine($"lenA = {lenA}"); // 5cm
        Console.WriteLine($"lenB = {lenB}"); // 5cm
        Console.WriteLine($"Are the two units equal? {areEqual}");
    }
}
