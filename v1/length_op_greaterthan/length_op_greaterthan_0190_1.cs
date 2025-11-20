using System;
using Aspose.Svg.Drawing;          // Length, Unit are defined here

class Program
{
    static void Main()
    {
        // Create two Length objects – both expressed in inches
        Length lengthA = Unit.FromInches(5.0);   // 5 inches
        Length lengthB = Unit.FromInches(3.0);   // 3 inches

        // Use the overloaded > operator (Length.op_GreaterThan)
        bool isAGreater = lengthA > lengthB;

        Console.WriteLine($"Is {lengthA.Value} {lengthA.Unit} > {lengthB.Value} {lengthB.Unit}? {isAGreater}");
        // Output: Is 5 In > 3 In? True
    }
}
