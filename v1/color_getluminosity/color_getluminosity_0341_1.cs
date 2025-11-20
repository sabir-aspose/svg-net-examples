using System;
using Aspose.Svg.Drawing;          // Color lives in this namespace

class Program
{
    static void Main()
    {
        // Create a few colors
        Color red   = Color.Red;          // predefined red
        Color green = new Color(0, 128, 0); // custom dark‑green

        // Get their luminosities
        float redLum   = red.GetLuminosity();
        float greenLum = green.GetLuminosity();

        // Show the results
        Console.WriteLine($"Red luminosity   : {redLum}");
        Console.WriteLine($"Green luminosity : {greenLum}");
    }
}
