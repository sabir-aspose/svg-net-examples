using System;
using Aspose.Svg.Rendering;          // GraphicContext, StrokeLineJoin
using Aspose.Svg;                    // IBrush, SolidBrush, Color

class Program
{
    static void Main()
    {
        // 1. Create a fresh graphic context
        GraphicContext gc = new GraphicContext();

        // 2. Choose the joint style you want
        gc.LineJoin = StrokeLineJoin.Round;   // try Miter, Round, or Bevel

        // 3. (Optional) set other stroke parameters so the line is visible
        gc.LineWidth = 5f;
        gc.StrokeBrush = new SolidBrush(Color.Black);

        // 4. Define a simple path – three connected line segments
        //    (the actual Path creation API is not shown in the docs,
        //     so we assume a Path object named `path` exists.)
        // Path path = new Path("M 50,50 L 150,50 L 150,150 L 50,150 Z");

        // 5. Stroke the path – the corners will use the Round join we set
        // gc.Stroke(path);   // uncomment when a Path object is available

        // 6. Show the current setting (for demo purposes)
        Console.WriteLine($"Current LineJoin: {gc.LineJoin}");
    }
}
