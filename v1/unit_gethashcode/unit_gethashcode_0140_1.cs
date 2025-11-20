using System;
using Aspose.Svg.Drawing;   // Unit lives in this namespace

class Program
{
    static void Main()
    {
        // Create a Unit – the default constructor is sufficient for the demo.
        Unit length = new Unit();          // e.g., represents “0” in the default unit type

        // Obtain its hash code
        int hash = length.GetHashCode();

        // Show the result
        Console.WriteLine($"Hash code for the Unit instance: {hash}");
    }
}
