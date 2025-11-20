using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;          // contains IBrush, BrushType and concrete brushes

class Program
{
    static void Main()
    {
        // Create a simple solid‑color brush (the concrete class name follows the Aspose.SVG naming convention)
        using (IBrush brush = new SolidColorBrush(Color.Black))
        {
            // Query the brush type
            BrushType type = brush.Type;

            // Show the result
            Console.WriteLine($"The brush is of type: {type}");
        }
    }
}
