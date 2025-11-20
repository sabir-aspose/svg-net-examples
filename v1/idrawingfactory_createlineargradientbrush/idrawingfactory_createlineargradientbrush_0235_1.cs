using System;
using System.Drawing;                     // RectangleF, Color
using Aspose.Svg.Drawing;                 // IDrawingFactory, IInterpolationColor, ILinearGradientBrush

class Program
{
    static void Main()
    {
        // 1️⃣ Get a drawing factory – the concrete implementation is supplied by Aspose.SVG.
        IDrawingFactory factory = new Aspose.Svg.Drawing.DrawingFactory();

        // 2️⃣ Define the rectangle that will hold the gradient.
        RectangleF gradientRect = new RectangleF(0, 0, 300, 150);

        // 3️⃣ Create the interpolation colours (position 0 = Red, position 1 = Blue).
        IInterpolationColor[] colors = new IInterpolationColor[]
        {
            factory.CreateInterpolationColor(Color.Red, 0f),   // start colour
            factory.CreateInterpolationColor(Color.Blue, 1f)   // end colour
        };

        // 4️⃣ Build the linear‑gradient brush.
        ILinearGradientBrush linearBrush = factory.CreateLinearGradientBrush(gradientRect, colors);
        linearBrush.Angle = 45;   // optional: rotate the gradient 45°

        // 5️⃣ Use the brush – here we just show that it was created.
        Console.WriteLine($"Linear gradient brush created. Angle = {linearBrush.Angle}°");
        // In a real scenario you would pass `linearBrush` to a drawing method,
        // e.g., a shape’s Fill property when rendering an SVG document.
    }
}
