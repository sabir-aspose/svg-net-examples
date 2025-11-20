using System;
using Aspose.Svg;
using Aspose.Svg.Rendering;
using Aspose.Svg.Drawing;   // contains StrokeLineCap enum

class Program
{
    static void Main()
    {
        // 1. Create a new graphic context
        var gc = new GraphicContext();

        // 2. (optional) set line width so the cap is visible
        gc.LineWidth = 10f;

        // 3. Choose the cap style – here we use a rounded end
        gc.LineCap = StrokeLineCap.Round;

        // 4. Build a simple path (MoveTo / LineTo are typical, but omitted here)
        //    In a real scenario you would add the path commands before stroking.

        // 5. Stroke the path – the line will end with a round cap
        //    gc.Stroke();   // uncomment when a path is defined

        // 6. Demonstrate that the property is set
        Console.WriteLine($"LineCap is set to: {gc.LineCap}");
    }
}
