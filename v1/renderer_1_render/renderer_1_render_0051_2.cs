using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Devices;   // contains concrete device implementations

class Program
{
    static void Main()
    {
        // 1. Load the SVG document (the source to be rendered)
        var svgDoc = new SvgDocument("sample.svg");

        // 2. Create an output device – a PNG file in this case
        //    (SvgDevice implements IDevice and writes the result to a file)
        using (var device = new SvgDevice("output.png"))
        {
            // 3. Create a renderer for SvgDocument and render
            using (var renderer = new SvgRenderer())
            {
                renderer.Render(device, svgDoc);
            }
        }

        Console.WriteLine("SVG has been rendered to output.png");
    }
}
