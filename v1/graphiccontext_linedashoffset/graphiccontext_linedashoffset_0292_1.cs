using System;
using System.Drawing;                     // PointF
using Aspose.Svg.Rendering;               // GraphicContext, Device, etc.

class Program
{
    static void Main()
    {
        // 1. Create a fresh graphic context.
        var gc = new GraphicContext();

        // 2. Define a dash pattern: 5‑unit dash, 3‑unit gap.
        gc.LineDashPattern = new float[] { 5f, 3f };

        // 3. Shift the start of the pattern by 2 units.
        gc.LineDashOffset = 2f;   // <-- the property we are demonstrating

        // 4. Set a visible line width (otherwise the stroke is invisible).
        gc.LineWidth = 2f;

        // 5. Build a simple path – a straight line from (10,10) to (200,10).
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        path.StartFigure();
        path.AddLine(10, 10, 200, 10);
        path.CloseFigure();

        // 6. Assign the path to the context and stroke it.
        gc.CurrentPath = path;   // (CurrentPath is part of GraphicContext in the library)
        gc.Stroke();

        // 7. (Optional) Write the current offset value to the console.
        Console.WriteLine($"Line dash offset applied: {gc.LineDashOffset}");
    }
}
