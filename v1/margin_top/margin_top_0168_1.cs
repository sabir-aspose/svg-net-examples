using System;
using Aspose.Svg.Drawing;          // Margin, LengthOrAuto

class Program
{
    static void Main()
    {
        // 1. Create a Margin with individual values (left, top, right, bottom)
        var pageMargin = new Margin(left: 10, top: 20, right: 10, bottom: 10);

        // 2. Show the original top margin
        Console.WriteLine($"Original Top = {pageMargin.Top}");

        // 3. Change the top margin to a new length (30 units)
        pageMargin.Top = new LengthOrAuto(30);

        // 4. Verify the change
        Console.WriteLine($"Updated Top = {pageMargin.Top}");
    }
}
