using System;
using Aspose.Svg;
using Aspose.Svg.Drawing;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Obtain the drawing factory from the document.
        IDrawingFactory factory = doc.DrawingFactory;

        // 3. Create a linear gradient brush (the concrete type implements ILinearGradientBrush).
        ILinearGradientBrush gradient = factory.CreateLinearGradientBrush();

        // 4. Define custom fall‑off using BlendFactors and BlendPositions.
        //    – BlendFactors: intensity at each stop (0 = transparent, 1 = full colour)
        //    – BlendPositions: relative position along the gradient line (0‑1)
        gradient.BlendFactors   = new float[] { 0.0f, 0.7f, 1.0f };
        gradient.BlendPositions = new float[] { 0.0f, 0.5f, 1.0f };

        // 5. (Optional) set the colour stops that the gradient will interpolate.
        gradient.InterpolationColors = new IInterpolationColor[]
        {
            factory.CreateInterpolationColor(0.0f, Color.Red),
            factory.CreateInterpolationColor(1.0f, Color.Blue)
        };

        // 6. Use the brush to fill a rectangle via the rendering context.
        var gc = new GraphicContext(doc);
        gc.FillBrush = gradient;               // apply the brush
        gc.FillRectangle(0, 0, 200, 100);      // draw a filled rectangle

        // 7. Save the SVG file.
        doc.Save("gradient_blend.svg");
        Console.WriteLine("SVG saved – check gradient_blend.svg");
    }
}
