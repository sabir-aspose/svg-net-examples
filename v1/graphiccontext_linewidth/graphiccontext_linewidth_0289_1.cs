using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;   // contains GraphicContext

class Program
{
    static void Main()
    {
        // Create a fresh graphic context
        GraphicContext gc = new GraphicContext();

        // Default line width (usually 1). Change it to 4 pixels.
        gc.LineWidth = 4.0f;

        // Verify the value
        Console.WriteLine($"Current line width: {gc.LineWidth}");

        // -------------------------------------------------
        // In a real rendering scenario you would pass this
        // GraphicContext to a renderer (e.g., SvgRenderer) so
        // that all stroked paths are drawn with the thickness
        // you set above.
        // -------------------------------------------------
    }
}
