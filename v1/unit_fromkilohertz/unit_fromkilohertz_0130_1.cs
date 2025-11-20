using System;
using Aspose.Svg.Drawing;   // contains Unit, Frequency, UnitType

class Program
{
    static void Main()
    {
        // Create a Frequency of 2.5 kHz
        Frequency freq = Unit.FromKiloHertz(2.5);

        // Show the created object (its ToString implementation prints the value and unit)
        Console.WriteLine($"Frequency: {freq}");

        // Example of using the Frequency in an SVG attribute (optional)
        // var svgDoc = new SvgDocument();
        // svgDoc.Root.SetAttribute("frequency", freq);
        // svgDoc.Save("output.svg");
    }
}
