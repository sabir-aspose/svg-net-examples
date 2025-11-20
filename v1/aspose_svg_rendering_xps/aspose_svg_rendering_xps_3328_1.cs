using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Xps;

class Program
{
    static void Main()
    {
        // 1. Load the SVG file
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create an XPS device that writes to a file
        using var xpsDevice = new XpsDevice("sample.xps");

        // 3. (Optional) configure rendering options
        var xpsOptions = new XpsRenderingOptions();
        // e.g. xpsOptions.BackgroundColor = System.Drawing.Color.White;   // if such property exists

        // 4. Render the SVG into the XPS device
        using var renderer = new Renderer();
        renderer.Render(svgDoc, xpsDevice, xpsOptions);

        // XpsDevice.Dispose() is called automatically by the using‑block
        Console.WriteLine("SVG has been rendered to XPS.");
    }
}
