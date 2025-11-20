using System;
using Aspose.Svg;
using Aspose.Svg.Services;   // IDeviceInformationService and Resolution live here

// A very simple implementation of IDeviceInformationService.
// In real scenarios you would obtain an implementation from Aspose.SVG
// (e.g., via a rendering context), but for demonstration we can create our own.
class MyDeviceInfo : IDeviceInformationService
{
    public Resolution HorizontalResolution { get; set; }
    public Resolution VerticalResolution   { get; set; }
    public Size       ScreenSize          { get; set; }
    public Size       WindowSize          { get; set; }
}

class Program
{
    static void Main()
    {
        // Create the device‑information object
        var deviceInfo = new MyDeviceInfo();

        // Set the vertical resolution to 96 dpi (typical screen DPI)
        deviceInfo.VerticalResolution = new Resolution(96);

        // (Optional) also set the horizontal resolution for completeness
        deviceInfo.HorizontalResolution = new Resolution(96);

        // Show the value – you could now pass this object to rendering APIs
        Console.WriteLine($"Vertical DPI = {deviceInfo.VerticalResolution.Dpi}");
    }
}
