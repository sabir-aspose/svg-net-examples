using System;
using Aspose.Svg.Drawing;   // contains Unit, Resolution

class Program
{
    static void Main()
    {
        // Create a resolution of 300 DPI
        Resolution dpiResolution = Unit.FromDotsPerInch(300);

        // Show the created object
        Console.WriteLine("Resolution: " + dpiResolution);
        // You could now pass dpiResolution to rendering/export APIs that need a Resolution.
    }
}
