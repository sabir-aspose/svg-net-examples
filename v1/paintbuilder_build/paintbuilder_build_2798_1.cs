using System;
using System.Drawing;               // for System.Drawing.Color
using Aspose.Svg;                    // core Aspose.SVG namespace
using Aspose.Svg.Builder;            // PaintBuilder lives here

class PaintBuilderDemo
{
    static void Main()
    {
        // 1. Simple solid colour
        string solid = new PaintBuilder()
                           .Color(Color.CornflowerBlue)   // set a concrete colour
                           .Build();                      // → "rgb(100,149,237)"
        Console.WriteLine($"Solid colour paint: {solid}");

        // 2. Use the special keyword “none”
        string none = new PaintBuilder()
                          .None()                         // set paint to 'none'
                          .Build();                       // → "none"
        Console.WriteLine($"None paint: {none}");

        // 3. Use the context‑fill keyword (inherits the current fill colour)
        string ctxFill = new PaintBuilder()
                             .ContextFill()
                             .Build();                     // → "context-fill"
        Console.WriteLine($"Context‑fill paint: {ctxFill}");

        // 4. Reference a paint server (e.g., a gradient) with a fallback colour
        string gradient = new PaintBuilder()
                              .PaintServerId("myGradient", Color.LightGray)
                              .Build();                     // → "url(#myGradient) rgb(211,211,211)"
        Console.WriteLine($"Paint‑server reference: {gradient}");
    }
}
