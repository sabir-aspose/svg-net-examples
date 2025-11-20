using System;
using Aspose.Svg;
using Aspose.Svg.Services;          // IDeviceInformationService
using Aspose.Svg.Rendering.Image;   // Resolution

// A very simple implementation of IDeviceInformationService
class MyDeviceInfo : IDeviceInformationService
{
    public Resolution HorizontalResolution { get; set; }
    public Resolution VerticalResolution   { get; set; }
    public Size       ScreenSize           { get; set; }
    public Size       WindowSize           { get; set; }
}

class Program
{
    static void Main()
    {
        // Create the device‑information object
        var deviceInfo = new MyDeviceInfo();

        // Set a horizontal resolution of 96 dpi (common screen DPI)
        deviceInfo.HorizontalResolution = new Resolution(96, 96); // X‑dpi, Y‑dpi

        // (Optional) set the matching vertical resolution
        deviceInfo.VerticalResolution = new Resolution(96, 96);

        // Show the value
        Console.WriteLine($"Horizontal DPI: {deviceInfo.HorizontalResolution.DpiX}");
    }
}
