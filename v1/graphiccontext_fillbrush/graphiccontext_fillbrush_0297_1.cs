using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;          // IBrush and its derived interfaces

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (any simple SVG will do)
        var doc = new SvgDocument();
        doc.Load("input.svg");

        // 2. Create a rendering device – here we use the default SVG device.
        //    The device gives us a GraphicContext that we can configure.
        var device = new SvgDevice();               // Device that renders to SVG
        var renderingOptions = new RenderingOptions(); // default options
        var graphicContext = new GraphicContext();  // fresh context for the device

        // 3. Create a brush.  In real code you would obtain a concrete IBrush
        //    implementation (e.g., SolidBrush, GradientBrush, TextureBrush)
        //    from a drawing factory.  For the purpose of this example we just
        //    show the property usage.
        IBrush myFillBrush = CreateSolidBrush(Color.Red); // <-- user‑defined helper

        // 4. Assign the brush to the context
        graphicContext.FillBrush = myFillBrush;

        // 5. Render the document using the configured context
        device.Render(doc, graphicContext, renderingOptions);

        // 6. Save the rendered result
        device.Save("output.svg");

        Console.WriteLine("Rendered SVG saved as output.svg");
    }

    // Helper that creates a solid‑colour brush.
    // The actual implementation depends on the Aspose.SVG version you use.
    static IBrush CreateSolidBrush(Color color)
    {
        // Aspose.SVG provides a concrete SolidBrush class that implements ISolidBrush.
        // Replace the line below with the appropriate factory call in your project.
        return new SolidBrush(color);   // <-- concrete class that implements IBrush
    }
}
