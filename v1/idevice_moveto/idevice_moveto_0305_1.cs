using System;
using System.Drawing;                     // PointF
using Aspose.Svg.Rendering;               // IDevice
using Aspose.Svg.Rendering.Xps;           // XpsDevice

class Program
{
    static void Main()
    {
        // Where the XPS output will be written
        const string outFile = "SimplePath.xps";

        // XpsDevice implements IDevice, so we can call MoveTo on it
        using (var device = new XpsDevice(outFile))
        {
            // 1️⃣ Start a new sub‑path at (50, 50)
            device.MoveTo(new PointF(50, 50));

            // 2️⃣ Draw a straight line to (200, 150)
            device.LineTo(new PointF(200, 150));

            // 3️⃣ Finish the drawing operation
            device.Flush();
        }

        Console.WriteLine($"XPS file created: {outFile}");
    }
}
