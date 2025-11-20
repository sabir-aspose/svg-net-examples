using System;
using System.Drawing;               // for Color
using Aspose.Svg;                  // core SVG types
using Aspose.Svg.Builder;          // PaintBuilder

class PaintServerIdDemo
{
    static void Main()
    {
        // 1. Build a paint value that references a gradient with id "myGrad"
        //    and falls back to solid red if the gradient is unavailable.
        string paintValue = new PaintBuilder()
                                .PaintServerId("myGrad", Color.Red)
                                .Build();

        // 2. The resulting string can be assigned to any SVG attribute that
        //    expects a paint value (e.g., fill or stroke).
        Console.WriteLine("SVG paint attribute = " + paintValue);
        // Output: SVG paint attribute = url(#myGrad) red
    }
}
