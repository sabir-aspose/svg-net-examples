using System;
using System.Drawing;                     // for Color, SolidBrush, RectangleF
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any valid SVG file)
        var doc = new Document("sample.svg");

        // 2. Create a rendering device – the base Device class implements IDevice
        using (Device device = new Device())
        {
            // 3. Begin a new page (size 400×300 points)
            device.BeginPage(new SizeF(400, 300));

            // 4. Access the graphic context and change a parameter
            GraphicContext gc = device.GraphicContext;
            gc.FillBrush = new SolidBrush(Color.Red);   // future fills will be red

            // 5. Add a rectangle to the current path and fill it
            device.AddRect(new RectangleF(50, 50, 200, 150));
            device.Fill();   // uses the FillBrush set above

            // 6. Finish the page and write the result to a PNG file
            using (var outStream = File.OpenWrite("output.png"))
            {
                device.OutputStream = outStream;
                device.EndPage();   // flushes drawing commands
            }
        }

        Console.WriteLine("Rendered PNG saved as output.png");
    }
}
