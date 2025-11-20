using System;
using Aspose.Svg.Drawing;          // Color lives here

class Program
{
    static void Main()
    {
        // 1. Start with a known colour (red)
        Color original = Color.Red;

        // 2. Show its original luminosity
        Console.WriteLine($"Original luminosity: {original.GetLuminosity():F3}");

        // 3. Create a brighter version by adding 0.2 to the luminosity
        Color brighter = original.AddLuminosity(0.2f);

        // 4. Display the new luminosity
        Console.WriteLine($"Brighter luminosity: {brighter.GetLuminosity():F3}");

        // 5. (optional) Show that the original colour is unchanged
        Console.WriteLine($"Original still: {original.GetLuminosity():F3}");
    }
}
