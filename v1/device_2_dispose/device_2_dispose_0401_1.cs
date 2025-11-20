using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;          // contains Device<TGraphicContext,TRenderingOptions>

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var svgDoc = new SvgDocument("input.svg");

        // 2. Create a rendering device.
        //    Replace <MyGraphicContext> and <MyRenderingOptions> with the concrete
        //    types you need (e.g. GdiPlusGraphicsContext / GdiPlusRenderingOptions).
        var device = new Device<MyGraphicContext, MyRenderingOptions>(svgDoc);

        try
        {
            // 3. Perform rendering – the exact API depends on the chosen context.
            //    For illustration we just call a hypothetical Render() method.
            device.Render();                     // <-- actual rendering call
            Console.WriteLine("Rendering completed.");
        }
        finally
        {
            // 4. Release unmanaged resources explicitly
            device.Dispose();                    // frees native buffers, handles, etc.
        }

        // Alternatively, wrap the device in a using‑statement so Dispose() is called automatically:
        // using (var device = new Device<MyGraphicContext, MyRenderingOptions>(svgDoc))
        // {
        //     device.Render();
        // }
    }
}
