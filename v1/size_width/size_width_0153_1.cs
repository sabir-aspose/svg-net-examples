using System;
using Aspose.Svg.Drawing;   // Size and Length live here

class Program
{
    static void Main()
    {
        // Create a Size of 300 px width and 200 px height
        Size canvasSize = new Size(300, 200);

        // Read the horizontal component
        Length currentWidth = canvasSize.Width;

        // Output the width (Length.ToString() gives a readable value)
        Console.WriteLine($"Canvas width = {currentWidth}");

        // Change the width to 500 px
        canvasSize.Width = new Length(500);

        Console.WriteLine($"New canvas width = {canvasSize.Width}");
    }
}
