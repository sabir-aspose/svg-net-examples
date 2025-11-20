using System;
using Aspose.Svg.Drawing;          // Page and Margin classes

class Program
{
    static void Main()
    {
        // Create a new Page object
        Page page = new Page();

        // Set the whole margin at once – left, top, right, bottom (in pixels)
        page.Margin = new Margin(left: 10, top: 20, right: 30, bottom: 40);

        // Read the right‑margin value
        var rightMargin = page.Margin.Right;   // LengthOrAuto

        // Show the value (its ToString() gives a readable representation)
        Console.WriteLine($"Right margin = {rightMargin}");
    }
}
