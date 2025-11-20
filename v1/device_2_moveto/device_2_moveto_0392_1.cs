using System;
using System.Drawing;
using Aspose.Svg.Rendering;          // IDevice lives here

// Very small device that only cares about MoveTo
class LoggingDevice : IDevice
{
    public void MoveTo(PointF pt)
    {
        Console.WriteLine($"MoveTo → ({pt.X}, {pt.Y})");
    }

    // The other IDevice members are not needed for this demo
    public void LineTo(PointF pt)               => throw new NotImplementedException();
    public void ClosePath()                     => throw new NotImplementedException();
    public void RestoreGraphicContext()         => throw new NotImplementedException();
    // … add other members if the compiler demands them
}

class Program
{
    static void Main()
    {
        IDevice device = new LoggingDevice();

        // First MoveTo – starts a new sub‑path at (30, 40)
        device.MoveTo(new PointF(30, 40));

        // Second MoveTo – overrides the previous one, now at (120, 80)
        device.MoveTo(new PointF(120, 80));
    }
}
