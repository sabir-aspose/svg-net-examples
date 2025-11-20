using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;
using Aspose.Svg.Rendering.Enums;   // contains FillRule

class Program
{
    static void Main()
    {
        // 1. Prepare an output stream (XPS file)
        using var outStream = new FileStream("triangle.xps", FileMode.Create);

        // 2. Create a device that implements IDevice – XpsDevice is a concrete one
        IDevice device = new XpsDevice(outStream);

        // 3. Start a new page (size 200x200 points)
        device.BeginPage(200, 200);

        // 4. Build a simple triangular path
        device.MoveTo(50, 150);   // start point
        device.LineTo(150, 150);
        device.LineTo(100, 50);
        device.ClosePath();      // closes the triangle

        // 5. Fill the triangle – using the EvenOdd rule (any rule works for a simple shape)
        device.Fill(FillRule.EvenOdd);

        // 6. Finish the page and flush the output
        device.EndPage();
        device.Flush();

        Console.WriteLine("triangle.xps created.");
    }
}
