using System;
using System.IO;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Rendering.Image;

class Program
{
    static void Main()
    {
        // 1. Load the SVG document.
        var svg = new SvgDocument(@"sample.svg");

        // 2. Prepare rendering options (TRenderingOptions).
        var imgOptions = new ImageRenderingOptions();          // default = PNG
        imgOptions.BackgroundColor = System.Drawing.Color.White;

        // 3. Create the concrete device (Device<TGraphicContext,TRenderingOptions>).
        using var device = new ImageDevice(imgOptions);

        // 4. (optional) Examine the base‑class members.
        Console.WriteLine($"GraphicContext type : {device.GraphicContext.GetType().Name}");
        Console.WriteLine($"Options type        : {device.Options.GetType().Name}");
        Console.WriteLine($"PageWritingStrategy : {device.Configuration.PageWritingStrategy}");

        // 5. Render the SVG into a memory stream and save to disk.
        using var outStream = new MemoryStream();
        device.OutputStream = outStream;          // set the output stream
        device.Render(svg);                       // perform rendering

        File.WriteAllBytes("output.png", outStream.ToArray());
        Console.WriteLine("SVG rendered to output.png");
    }
}
