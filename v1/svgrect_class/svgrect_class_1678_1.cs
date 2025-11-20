using System;
using Aspose.Svg;                 // General Aspose.SVG namespace
using Aspose.Svg.DataTypes;       // SVGRect lives here

class Program
{
    static void Main()
    {
        // Create a rectangle at (10,20) with size 200×100 user units
        var rect = new SVGRect
        {
            X      = 10,
            Y      = 20,
            Width  = 200,
            Height = 100
        };

        // Use the rectangle – for example, print its values
        Console.WriteLine($"Rect: X={rect.X}, Y={rect.Y}, " +
                          $"W={rect.Width}, H={rect.Height}");

        // When done, release any unmanaged resources
        rect.Dispose();
    }
}
