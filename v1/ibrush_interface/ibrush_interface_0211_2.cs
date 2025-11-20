using System;
using Aspose.Svg.Drawing;          // IBrush, ISolidBrush, BrushType, SolidBrush
using Aspose.Svg;                  // (optional, for other SVG work)

class Program
{
    static void Main()
    {
        // 1. Create a solid‑color brush (red in this case)
        using (ISolidBrush solid = new SolidBrush(System.Drawing.Color.Red))
        {
            // 2. Treat it as the base IBrush interface
            IBrush brush = solid;

            // 3. Query the brush type
            BrushType brushType = brush.Type;

            // 4. Output the result
            Console.WriteLine($"Brush type: {brushType}");   // Expected: Solid
        }   // 5. The brush is disposed automatically here
    }
}
