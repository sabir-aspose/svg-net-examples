using System;
using System.Drawing;                     // PointF, Color, Font, SolidBrush
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;          // ImageDevice

class Program
{
    static void Main()
    {
        // 1. Create an image device (PNG, 200×100) – it provides a GraphicContext.
        using var device = new ImageDevice("output.png", 200, 100);
        GraphicContext gc = device.GraphicContext;   // the current context

        // 2. Set graphics parameters.
        gc.FillBrush = new SolidBrush(Color.CornflowerBlue);
        gc.Font = new Font("Arial", FontStyle.Regular);
        gc.FontSize = 24;                     // points
        gc.CharacterSpacing = 0.5f;           // optional

        // 3. Draw stroked text at a given position.
        gc.StrokeText("Hello Aspose!", new PointF(10, 60));

        // 4. Flush the device – the PNG file is written.
        device.Flush();

        Console.WriteLine("Image saved to output.png");
    }
}
