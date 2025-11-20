using System;
using System.Drawing;                     // for Size
using Aspose.Svg;
using Aspose.Svg.Services;

namespace DeviceInfoDemo
{
    // 1️⃣ Simple implementation of IDeviceInformationService
    public class MyDeviceInfoService : IDeviceInformationService
    {
        public string Name { get; set; } = "MyDeviceInfo";

        public double HorizontalResolution { get; set; } = 96;   // 96 dpi (default web)
        public double VerticalResolution   { get; set; } = 96;

        public Size ScreenSize { get; set; } = new Size(1920, 1080);
        public Size WindowSize { get; set; } = new Size(800, 600);
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣ Create the runtime service and plug in our device info
            IRuntimeService runtime = new RuntimeService();
            runtime.DeviceInformation = new MyDeviceInfoService();

            // 3️⃣ Load an SVG document (replace with your own file)
            var doc = new Document("sample.svg", runtime);

            // 4️⃣ Render the SVG to a bitmap using the device settings above
            var bitmap = doc.RenderToBitmap();

            // 5️⃣ Save the result
            bitmap.Save("output.png");
            Console.WriteLine("Rendered image saved as output.png");
        }
    }
}
