using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;          // XpsDevice and XpsGraphicContext
using Aspose.Svg.Rendering.Image;        // (optional) for ImageDevice

class Program
{
    static void Main()
    {
        // 1️⃣ Load a tiny SVG document (could also be loaded from a file)
        string svgXml = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
                            <rect x='10' y='10' width='180' height='180' />
                          </svg>";
        var document = new SVGDocument(svgXml);

        // 2️⃣ Create an XPS rendering device (output will be written to a stream)
        using var outStream = new MemoryStream();
        var xpsDevice = new XpsDevice(outStream);

        // 3️⃣ Access the device’s graphic context and change a parameter
        //    (here we set the fill brush to solid red)
        xpsDevice.GraphicContext.FillBrush = new SolidBrush(Color.Red);

        // 4️⃣ Render the SVG document with the modified context
        document.Render(xpsDevice);

        // 5️⃣ Save the XPS file to disk (optional)
        File.WriteAllBytes("output.xps", outStream.ToArray());
        Console.WriteLine("XPS file written – rectangle is filled red.");
    }
}
