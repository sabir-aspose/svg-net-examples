using System;
using Aspose.Svg.Drawing;          // Size, Length, Unit

class Program
{
    static void Main()
    {
        // 1️⃣ Size with pixel integers
        Size pixelSize = new Size(800, 600);
        Console.WriteLine($"Pixel size – Width: {pixelSize.Width}, Height: {pixelSize.Height}");

        // 2️⃣ Size with Length objects (e.g., centimeters)
        Length w = Unit.FromCentimeters(21.0);   // A4 width
        Length h = Unit.FromCentimeters(29.7);   // A4 height
        Size cmSize = new Size(w, h);
        Console.WriteLine($"CM size – Width: {cmSize.Width}, Height: {cmSize.Height}");
    }
}
