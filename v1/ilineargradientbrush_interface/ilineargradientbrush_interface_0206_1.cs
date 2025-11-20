using System;
using System.Drawing;                     // RectangleF
using Aspose.Svg.Drawing;                 // drawing API

class Program
{
    static void Main()
    {
        // 1. Get a drawing factory (concrete implementation of IDrawingFactory)
        IDrawingFactory factory = new DrawingFactory();

        // 2. Define the gradient rectangle
        RectangleF gradRect = new RectangleF(0, 0, 200, 100);

        // 3. Create two colour stops (offset, color)
        IInterpolationColor[] stops = new IInterpolationColor[]
        {
            factory.CreateInterpolationColor(0.0f, Color.Red),
            factory.CreateInterpolationColor(1.0f, Color.Blue)
        };

        // 4. Create the linear‑gradient brush
        ILinearGradientBrush linBrush = factory.CreateLinearGradientBrush(gradRect, stops);

        // 5. Adjust additional properties (optional)
        linBrush.Angle = 45;                 // 45° clockwise
        linBrush.Rect = new RectangleF(10, 10, 180, 80);

        // 6. Show that the brush is ready to use
        Console.WriteLine($"Brush type: {linBrush.Type}");
        Console.WriteLine($"Angle: {linBrush.Angle}");
        Console.WriteLine($"Rect: {linBrush.Rect}");
    }
}
