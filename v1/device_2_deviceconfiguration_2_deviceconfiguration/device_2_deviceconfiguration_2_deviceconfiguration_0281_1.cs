using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;          // contains DeviceConfiguration, GraphicContext, RenderingOptions

class Program
{
    static void Main()
    {
        // 1. Create a configuration object for a generic device.
        //    The generic arguments are the base types that every device works with.
        var config = new DeviceConfiguration<GraphicContext, RenderingOptions>();

        // 2. (Optional) Change the page‑writing strategy.
        //    A concrete strategy class would be supplied here if you have one.
        // config.PageWritingStrategy = new PageWritingStrategy<GraphicContext, RenderingOptions>();

        // 3. Show that the object is ready to be passed to a device.
        Console.WriteLine("DeviceConfiguration instance created.");
    }
}
