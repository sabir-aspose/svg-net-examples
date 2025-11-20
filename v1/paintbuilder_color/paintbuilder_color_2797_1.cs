using System;
using System.Drawing;               // for System.Drawing.Color
using Aspose.Svg;                    // Aspose.SVG namespace
using Aspose.Svg.Builder;            // PaintBuilder lives here

class Program
{
    static void Main()
    {
        // 1. Create a PaintBuilder
        PaintBuilder paint = new PaintBuilder();

        // 2. Set the paint to a solid colour (red in this case)
        paint.Color(Color.Red);

        // 3. Build the final SVG paint string
        string svgPaint = paint.Build();

        // 4. Use the paint string – for demonstration we just print it
        Console.WriteLine($"SVG paint value: {svgPaint}");
        // Output: SVG paint value: rgb(255,0,0)
    }
}
