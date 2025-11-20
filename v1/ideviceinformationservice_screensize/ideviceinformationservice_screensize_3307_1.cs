using System;
using System.Drawing;                     // Size struct
using Aspose.Svg;                         // Core SVG types
using Aspose.Svg.Services;                // IDeviceInformationService

// A very small implementation of IDeviceInformationService.
// In real code you would normally obtain the service from the rendering
// pipeline, but for a self‑contained demo we implement the interface ourselves.
class MyDeviceInfo : IDeviceInformationService
{
    public string Name { get; set; } = "MyTestDevice";
    public string Description { get; set; } = "Demo device information service";

    // Horizontal / vertical resolution – optional for this demo
    public Resolution HorizontalResolution { get; set; } = new Resolution(96);
    public Resolution VerticalResolution   { get; set; } = new Resolution(96);

    // The size of the *screen* (the value we are interested in)
    public Size ScreenSize { get; set; }

    // The size of the *window* (viewport).  Often set to the same value as ScreenSize.
    public Size WindowSize { get; set; }
}

class Program
{
    static void Main()
    {
        // 1️⃣ Create the device‑information object and set the screen size.
        var deviceInfo = new MyDeviceInfo
        {
            ScreenSize = new Size(1920, 1080),   // 1920 × 1080 px screen
            WindowSize = new Size(800, 600)     // viewport size used for rendering
        };

        // 2️⃣ Load an SVG document (any SVG file you have).
        var svgDoc = new SvgDocument();
        svgDoc.Load("sample.svg");

        // 3️⃣ (Optional) Attach the device information to the document.
        //    Aspose.SVG uses the service internally when layout or media queries are evaluated.
        svgDoc.DeviceInformation = deviceInfo;   // property exists on SvgDocument in the library

        // 4️⃣ Render the SVG to a bitmap (illustrative – uses the default rendering device).
        using var bitmap = svgDoc.RenderToBitmap(deviceInfo.WindowSize);
        bitmap.Save("output.png");
        Console.WriteLine("Rendered with screen size {0}×{1}", 
                          deviceInfo.ScreenSize.Width, deviceInfo.ScreenSize.Height);
    }
}
