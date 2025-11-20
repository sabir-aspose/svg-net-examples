using System;
using Aspose.Svg.Drawing;   // UnitType lives in this namespace

class Program
{
    static void Main()
    {
        // Create a few UnitType values
        UnitType auto = UnitType.Auto;   // measurement is not defined
        UnitType ch   = UnitType.Ch;     // measurement relative to the width of the “0”

        // Get their hash codes
        int autoHash = auto.GetHashCode();
        int chHash   = ch.GetHashCode();

        // Show the results – useful when the values are keys in a dictionary, etc.
        Console.WriteLine($"UnitType.Auto hash code = {autoHash}");
        Console.WriteLine($"UnitType.Ch   hash code = {chHash}");
    }
}
