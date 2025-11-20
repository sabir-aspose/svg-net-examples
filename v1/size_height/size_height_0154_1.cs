using System;
using Aspose.Svg.Drawing;          // Size, Length, Unit

class Program
{
    static void Main()
    {
        // Create a Size of 200 px width and 100 px height
        Size canvasSize = new Size(200, 100);

        // Show the original height (in pixels)
        Console.WriteLine($"Original height: {canvasSize.Height.Value}{canvasSize.Height.Type}");

        // Change the height to 2 inches
        canvasSize.Height = Unit.FromInches(2);   // Length in inches

        // Verify the change
        Console.WriteLine($"New height: {canvasSize.Height.Value}{canvasSize.Height.Type}");
    }
}
