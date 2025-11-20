using System;
using System.Drawing;                     // PointF
using Aspose.Svg.Rendering;               // Device, GraphicContext, RenderingOptions

// A very small concrete device – in real code you would use one of Aspose.SVG’s
// built‑in devices (PDF, PNG, etc.). Here we just inherit the abstract class
// to demonstrate the LineTo call.
class MyDevice : Device<GraphicContext, RenderingOptions>
{
    public MyDevice() : base() { }

    public void DrawSimpleLine()
    {
        // Start a new sub‑path at (10,10)
        MoveTo(new PointF(10, 10));

        // Append a straight line to (150,80)
        LineTo(new PointF(150, 80));

        // Render the path (default stroke colour/width)
        Stroke();

        Console.WriteLine("Line drawn from (10,10) to (150,80).");
    }
}

class Program
{
    static void Main()
    {
        var device = new MyDevice();
        device.DrawSimpleLine();

        // If you had a real device (e.g. PdfDevice) you could now
        // save the output stream here.
    }
}
