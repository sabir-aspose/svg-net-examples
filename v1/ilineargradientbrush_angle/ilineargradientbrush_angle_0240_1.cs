using System;
using System.Drawing;                 // RectangleF
using Aspose.Svg.Drawing;            // ILinearGradientBrush, DrawingFactory

class Program
{
    static void Main()
    {
        // 1. Get a drawing factory (the entry point for creating drawing objects)
        var factory = new DrawingFactory();

        // 2. Create a linear‑gradient brush instance
        ILinearGradientBrush linBrush = factory.CreateLinearGradientBrush();

        // 3. Set the rectangle that defines the gradient’s start/end points
        linBrush.Rect = new RectangleF(0, 0, 300, 150);

        // 4. Rotate the gradient 45° clockwise from the X‑axis
        linBrush.Angle = 45f;

        // 5. (Optional) Show the configured value
        Console.WriteLine($"Linear gradient angle = {linBrush.Angle}°");

        // 6. The brush can now be assigned to a shape’s Fill property, e.g.:
        //    shape.Fill = linBrush;
        //    (Saving the SVG is omitted for brevity)
    }
}
