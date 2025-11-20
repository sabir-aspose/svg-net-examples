using System;
using System.Drawing;                 // Size struct
using Aspose.Svg;                     // Aspose.SVG namespace
using Aspose.Svg.Services;            // IDeviceInformationService

// A very simple implementation of IDeviceInformationService
class MyDeviceInfo : IDeviceInformationService
{
    // Required members – we only need WindowSize for this demo
    public Size WindowSize { get; set; }

    // The other members are present because the interface defines them,
    // but they are not used in this minimal example.
    public Size ScreenSize { get; set; }
    public Resolution HorizontalResolution { get; set; }
    public Resolution VerticalResolution { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
}

class Program
{
    static void Main()
    {
        // Create the service and set the window size
        var deviceInfo = new MyDeviceInfo
        {
            WindowSize = new Size(800, 600)   // width = 800 px, height = 600 px
        };

        // Output the current window size
        Console.WriteLine($"Window size: {deviceInfo.WindowSize.Width}x{deviceInfo.WindowSize.Height}");

        // Later you could pass this instance to an Aspose.SVG rendering component
        // (e.g., SvgDocument.Render(..., deviceInfo)) – the exact API call
        // depends on the rest of the Aspose.SVG library.
    }
}
