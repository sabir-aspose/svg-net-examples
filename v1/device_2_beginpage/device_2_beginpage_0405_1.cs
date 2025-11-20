using System;
using System.Drawing;                     // SizeF
using Aspose.Svg;                         // SVGDocument
using Aspose.Svg.Rendering;               // Device, IDevice

// NOTE: Replace `MyConcreteDevice` with the real device you need
// (e.g. PdfDevice, PngDevice, SvgDevice – any class that derives from Device<>).
class MyConcreteDevice : Device<GraphicContext, RenderingOptions>
{
    // The concrete device would normally expose a constructor that
    // receives the output stream or file name. Here we only illustrate
    // the page‑control calls; the rest of the implementation is provided
    // by Aspose.SVG.
}

class Program
{
    static void Main()
    {
        // Load an SVG file (or create one programmatically)
        var svg = new SVGDocument("sample.svg");

        // Create the rendering device – the actual type depends on the
        // desired output (PDF, PNG, etc.).  For the example we use a
        // placeholder concrete device.
        IDevice device = new MyConcreteDevice();

        // 1️⃣ Start a new page of 800 × 600 points
        device.BeginPage(new SizeF(800, 600));

        // 2️⃣ Render the SVG onto the current page
        svg.Render(device);

        // 3️⃣ Finish the page
        device.EndPage();

        // If the concrete device writes to a file/stream, the output is
        // already saved at this point.
        Console.WriteLine("Rendering completed.");
    }
}
