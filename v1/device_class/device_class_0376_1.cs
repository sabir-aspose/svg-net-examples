using System;
using Aspose.Svg.Rendering;          // contains Device
using Aspose.Svg.Rendering.Xps;      // contains XpsDevice

class Program
{
    static void Main()
    {
        // 1. Create a concrete rendering device – XpsDevice.
        //    The constructor that takes a file name creates the output stream internally.
        Device xpsDevice = new XpsDevice("output.xps");

        // 2. The device can now be passed to an SVG renderer (not shown here).
        //    For demonstration we just output its runtime type.
        Console.WriteLine($"Created rendering device: {xpsDevice.GetType().Name}");
    }
}
