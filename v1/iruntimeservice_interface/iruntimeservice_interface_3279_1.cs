using System;
using Aspose.Svg;               // core SVG types
using Aspose.Svg.Services;      // IRuntimeService definition

// A very small custom implementation – only the required property.
class MyRuntimeService : IRuntimeService
{
    // Give the script only 10 seconds to run.
    public TimeSpan JavaScriptTimeout { get; set; } = TimeSpan.FromSeconds(10);
}

class Program
{
    static void Main()
    {
        // Create and configure the runtime service.
        IRuntimeService runtime = new MyRuntimeService
        {
            // You can change the timeout at any time.
            JavaScriptTimeout = TimeSpan.FromSeconds(5)   // 5‑second limit
        };

        // (Illustrative) Load an SVG document – the actual loading code
        // depends on how you create the document in your project.
        var svgDoc = new SvgDocument();   // placeholder – no I/O shown

        // If you have a service container on the document you would
        // register the runtime service there (the exact API is not
        // shown in the current docs, so this line is only indicative):
        // svgDoc.Services.Add(runtime);

        Console.WriteLine($"JavaScript timeout is set to: {runtime.JavaScriptTimeout}");
    }
}
