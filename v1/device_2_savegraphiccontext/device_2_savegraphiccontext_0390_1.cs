using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Create an ImageDevice that will render to a PNG file.
        using var device = new ImageDevice("output.png");

        // 2. Obtain the graphic context (holds current drawing parameters).
        var gc = device.GraphicContext;

        // 3. Set a default fill brush (blue) and draw a rectangle.
        gc.FillBrush = new SolidBrush(Color.Blue);
        device.MoveTo(10, 10);
        device.LineTo(110, 10);
        device.LineTo(110, 110);
        device.LineTo(10, 110);
        device.ClosePath();
        device.Fill();               // draws blue rectangle

        // 4. Save the current graphic context state.
        device.SaveGraphicContext();

        // 5. Change only the fill brush (red) – the previous state is saved.
        gc.FillBrush = new SolidBrush(Color.Red);
        device.MoveTo(130, 10);
        device.LineTo(230, 10);
        device.LineTo(230, 110);
        device.LineTo(130, 110);
        device.ClosePath();
        device.Fill();               // draws red rectangle

        // 6. Restore the previously saved context (blue fill returns).
        device.RestoreGraphicContext();

        // 7. Draw another shape that uses the restored (blue) fill.
        device.MoveTo(250, 10);
        device.LineTo(350, 10);
        device.LineTo(350, 110);
        device.LineTo(250, 110);
        device.ClosePath();
        device.Fill();               // draws blue rectangle again

        // 8. Flush the device – the PNG file is written.
        device.Flush();

        Console.WriteLine("Image saved to output.png");
    }
}
