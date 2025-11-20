using System;
using Aspose.Svg.Drawing;   // contains Dimension, Length, Unit

class Program
{
    static void Main()
    {
        // Create a Length value – 5 centimeters
        Length length = Unit.FromCentimeters(5.0);

        // Dimension.ToString() (inherited by Length) gives the textual form
        string text = length.ToString();

        Console.WriteLine($"Length value: {text}");   // → Length value: 5cm
    }
}
