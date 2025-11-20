using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Create a Size using pixel values (width = 800, height = 600)
        Size pixelSize = new Size(800, 600);

        // 2. Create a Size using Length objects (2 inches × 1.5 inches)
        Length w = Unit.FromInches(2.0);
        Length h = Unit.FromInches(1.5);
        Size inchSize = new Size(w, h);

        // 3. Show the stored values
        Console.WriteLine($"Pixel Size – Width: {pixelSize.Width}, Height: {pixelSize.Height}");
        Console.WriteLine($"Inch Size  – Width: {inchSize.Width.GetValue(UnitType.In)} in, " +
                          $"Height: {inchSize.Height.GetValue(UnitType.In)} in");
    }
}
