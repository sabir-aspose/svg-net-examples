using System;
using Aspose.Svg.Drawing;   // Numeric lives in this namespace

class Program
{
    static void Main()
    {
        // Create a Numeric value – the constructor takes a double (or other numeric type)
        Numeric length = new Numeric(150.0);

        // Obtain its hash code
        int hash = length.GetHashCode();

        // Show the result
        Console.WriteLine($"Numeric value: {length.Value}  →  Hash code: {hash}");
    }
}
