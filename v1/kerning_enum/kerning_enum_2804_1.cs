using System;
using Aspose.Svg;                 // Core SVG classes
using Aspose.Svg.Builder;        // Contains the Kerning enum

class Program
{
    static void Main()
    {
        // Choose a kerning mode – here we explicitly enable normal kerning.
        Kerning kerningMode = Kerning.Normal;

        // Example of using the enum value.
        // In a real scenario you would assign it to a property that
        // controls the "font-kerning" attribute of a text element.
        Console.WriteLine($"Selected kerning mode: {kerningMode}");

        // Demonstrate the three possible values
        foreach (Kerning k in Enum.GetValues(typeof(Kerning)))
        {
            Console.WriteLine($"{(int)k} => {k}");
        }
    }
}
