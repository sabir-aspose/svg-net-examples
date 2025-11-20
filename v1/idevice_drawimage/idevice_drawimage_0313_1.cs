using System;
using System.Drawing;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;

class Program
{
    static void Main()
    {
        // 1️⃣ Load an SVG document (any SVG you want to render)
        var svgDoc = new Document("template.svg");

        // 2️⃣ Load a raster image that will be drawn onto the SVG
        byte[] imgData = File.ReadAllBytes("logo.png");   // PNG file
        // image format enum value – PNG in this case
        WebImageFormat imgFormat = WebImageFormat.Png;

        // 3️⃣ Create a rendering device (concrete implementation of IDevice)
        using (var device = new Device())
        {
            // Start the rendering process
            device.BeginDocument(svgDoc);
            device.BeginPage(new SizeF(800, 600));   // page size in points

            // 4️⃣ Draw the image at (100,100) with size 200×200 points
            var destRect = new RectangleF(100, 100, 200, 200);
            device.DrawImage(imgData, imgFormat, destRect);

            // Finish the page / document
            device.EndPage();
            device.EndDocument();

            // 5️⃣ Save the rendered result (PNG in this case)
            using (var outStream = File.Create("output.png"))
                device.Options.Save(outStream, WebImageFormat.Png);
        }

        Console.WriteLine("SVG rendered with embedded image – see output.png");
    }
}
