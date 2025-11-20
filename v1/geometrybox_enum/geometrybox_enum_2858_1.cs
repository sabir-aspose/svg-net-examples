using System;
using Aspose.Svg;
using Aspose.Svg.Builder;   // GeometryBox lives in this namespace

class Program
{
    static void Main()
    {
        // Choose the reference box you need for a mask/clip‑path
        GeometryBox reference = GeometryBox.BorderBox;

        // Show the selected value – in a real scenario you would pass
        // 'reference' to a MaskBuilder or ClipPathBuilder method that
        // accepts a GeometryBox argument.
        Console.WriteLine($"Selected GeometryBox: {reference}");

        // Simple switch to illustrate how you might react to each value
        switch (reference)
        {
            case GeometryBox.MarginBox:
                Console.WriteLine("Using the element's margin box.");
                break;
            case GeometryBox.BorderBox:
                Console.WriteLine("Using the element's border box.");
                break;
            case GeometryBox.PaddingBox:
                Console.WriteLine("Using the element's padding box.");
                break;
            case GeometryBox.ContentBox:
                Console.WriteLine("Using the element's content box.");
                break;
            case GeometryBox.FillBox:
                Console.WriteLine("Using the fill area as reference.");
                break;
            case GeometryBox.StrokeBox:
                Console.WriteLine("Using the stroke area as reference.");
                break;
            case GeometryBox.ViewBox:
                Console.WriteLine("Using the nearest SVG viewport.");
                break;
        }
    }
}
