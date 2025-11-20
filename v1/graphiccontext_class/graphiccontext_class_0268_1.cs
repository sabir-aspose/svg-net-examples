using System;
using System.Drawing;                     // Brush, SolidBrush, Color, PointF, Font
using Aspose.Svg.Rendering;               // GraphicContext, FillRule (if needed)

class Program
{
    static void Main()
    {
        // 1️⃣ Create a fresh graphic context
        var gctx = new GraphicContext();

        // 2️⃣ Configure drawing parameters
        gctx.FontSize = 24;                                   // text size
        gctx.Font = new Font("Arial", 24);                    // true‑type font
        gctx.FillBrush = new SolidBrush(Color.Blue);          // fill colour
        gctx.CharacterSpacing = 1.5f;                         // extra spacing

        // 3️⃣ Issue a drawing command – stroke the text at (50,100)
        gctx.StrokeText("Hello Aspose", new PointF(50, 100));

        // 4️⃣ (optional) Inspect information about the rendered text
        var txtInfo = gctx.TextInfo;
        Console.WriteLine($"Rendered text length: {txtInfo?.Length ?? 0}");
    }
}
