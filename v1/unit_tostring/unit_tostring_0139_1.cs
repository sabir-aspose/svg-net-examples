using System;
using Aspose.Svg.Drawing;   // Unit and Length live in this namespace

class Program
{
    static void Main()
    {
        // Create a Length value of 25.4 millimeters (1 inch)
        Length length = Unit.FromMillimeters(25.4);

        // Get the textual representation of the Length object
        string text = length.ToString();   // calls Unit.ToString()

        Console.WriteLine($"Length as string: {text}");
        // Example output: "Length: 25.4mm"
    }
}
