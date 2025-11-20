using System;
using Aspose.Svg.Drawing;   // Length, Unit, etc.

class Program
{
    static void Main()
    {
        // Create two Length objects – both expressed in inches.
        Length lengthA = Unit.FromInches(5.0);   // 5 in
        Length lengthB = Unit.FromInches(10.0);  // 10 in

        // Use the overloaded < operator (Length.op_LessThan).
        bool aIsSmaller = lengthA < lengthB;

        Console.WriteLine($"5 in < 10 in ? {aIsSmaller}");   // prints: True

        // Demonstrate the exception when units differ.
        try
        {
            // Suppose we had another Length created with a different resolution.
            // (In this simple demo we reuse the same factory, so no exception occurs.)
            bool result = lengthA < null;   // will throw ArgumentNullException
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Caught expected exception: {ex.Message}");
        }
    }
}
