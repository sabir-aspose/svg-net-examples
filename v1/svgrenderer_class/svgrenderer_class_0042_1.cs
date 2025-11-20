using System;
using Aspose.Svg;                     // SVGDocument, SvgRenderer
using Aspose.Svg.Rendering;           // IDevice (implementation required)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file
        var svgDoc = new SVGDocument("sample.svg");

        // 2. Create a renderer (default ctor)
        using var renderer = new SvgRenderer();

        // 3. Prepare a device – replace with a real IDevice implementation,
        //    for example ImageDevice, PdfDevice, etc.
        IDevice device = GetYourDevice();   // <-- implement or use a built‑in device

        // 4. Render the SVG onto the device
        renderer.Render(device, svgDoc);

        // 5. (optional) Save or display the rendered result
        SaveDeviceResult(device, "output.png");
    }

    // Placeholder helpers – replace with actual code for your chosen device
    static IDevice GetYourDevice() => throw new NotImplementedException();
    static void SaveDeviceResult(IDevice dev, string path) => throw new NotImplementedException();
}
