using System.Drawing;                 // PointF
using Aspose.Svg;                     // basic SVG types
using Aspose.Svg.Rendering;           // Device base class

// A very simple concrete device – in real code you would use one of the
// provided devices (e.g. SvgRenderer, PdfRenderer, etc.).
class SimpleDevice : Device
{
    // The base class already implements FillText, so we can just expose it.
    public void Draw()
    {
        // Fill the word "Hello" at (50, 100)
        FillText("Hello", new PointF(50, 100));
    }
}

class Program
{
    static void Main()
    {
        // Create the device
        var device = new SimpleDevice();

        // Perform the drawing operation
        device.Draw();

        // In a real scenario the device would write to a stream or file.
        // Here we just indicate that the call succeeded.
        System.Console.WriteLine("FillText executed.");
    }
}
