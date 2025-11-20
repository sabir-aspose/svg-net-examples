using System.Drawing;                 // RectangleF, Color
using Aspose.Svg;                     // SvgDocument, etc.
using Aspose.Svg.Drawing;             // IDrawingFactory, ILinearGradientBrush,
                                       // IInterpolationColor

class Program
{
    static void Main()
    {
        // 1. Create a drawing factory (obtained from a document or any other source)
        IDrawingFactory factory = new SvgDocument().CreateDrawingFactory();

        // 2. Define the gradient bounds
        RectangleF gradRect = new RectangleF(0, 0, 300, 150);

        // 3. Create interpolation colors (offset, colour)
        IInterpolationColor[] colors = new IInterpolationColor[]
        {
            factory.CreateInterpolationColor(0f, Color.Red),
            factory.CreateInterpolationColor(1f, Color.Blue)
        };

        // 4. Create the linear‑gradient brush
        ILinearGradientBrush linearBrush = factory.CreateLinearGradientBrush(gradRect, colors);

        // 5. Change the rectangle after creation – this moves the gradient start/end points
        linearBrush.Rect = new RectangleF(0, 0, 300, 300);   // a square gradient area

        // 6. Apply the brush to a shape (example with a rectangle)
        var rectShape = new Aspose.Svg.SvgRectangle(0, 0, 300, 200);
        rectShape.Fill = linearBrush;   // the rectangle will be filled with the gradient

        // 7. Save the SVG
        var doc = new SvgDocument();
        doc.AddChild(rectShape);
        doc.Save("LinearGradientRect.svg");
    }
}
