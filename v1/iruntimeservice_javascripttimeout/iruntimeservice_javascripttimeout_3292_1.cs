using System;
using Aspose.Svg;
using Aspose.Svg.Services;   // IRuntimeService lives here

class Program
{
    static void Main()
    {
        // Load an SVG that contains JavaScript
        var doc = new SvgDocument("input.svg");

        // Obtain the runtime service (exposed by the document)
        IRuntimeService runtime = doc.RuntimeService;

        // 1. Limit script execution to 5 seconds
        runtime.JavaScriptTimeout = TimeSpan.FromSeconds(5);

        // 2. (optional) – disable the timeout completely
        // runtime.JavaScriptTimeout = TimeSpan.FromMilliseconds(-1);

        // Render the SVG to PNG – the script will be cancelled
        // if it exceeds the timeout set above.
        using (var png = doc.RenderToBitmap())
        {
            png.Save("output.png");
        }

        Console.WriteLine("Rendering finished.");
    }
}
