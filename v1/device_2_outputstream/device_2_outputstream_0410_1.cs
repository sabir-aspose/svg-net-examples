using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.IO;          // ICreateStreamProvider, FileCreateStreamProvider

class Program
{
    static void Main()
    {
        // 1. Stream provider that creates a file stream for the output image
        ICreateStreamProvider streamProvider = new FileCreateStreamProvider(
            directory: @"C:\Temp",   // output folder
            name: "output.png");     // file name (extension decides format)

        // 2. Load the SVG document
        var svgDocument = new SvgDocument(@"C:\Temp\sample.svg");

        // 3. Create a rendering device (PNG in this case)
        //    The concrete device derives from Device<TGraphicContext,TRenderingOptions>
        //    and receives the stream provider in its constructor.
        using (var device = new SvgDevice(streamProvider))
        {
            // 4. Render the SVG – the device writes to its protected OutputStream internally
            device.Render(svgDocument);
        }

        Console.WriteLine("SVG rendered to C:\\Temp\\output.png");
    }
}
