using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the builder extensions
using Aspose.Svg.Rendering;        // for saving the document

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (800 × 600 px)
        var doc = new SvgDocument(800, 600);

        // 2. Add a rectangle and configure its appearance with the builder.
        //    The builder returned by AddRect implements IAttributeSetter /
        //    IPresentationAttributeSetter, therefore StrokeOpacity can be used.
        doc.Root()
           .AddRect(100, 100, 300, 200)          // x, y, width, height
           .Stroke(Color.Blue)                   // stroke colour
           .StrokeWidth(4)                        // stroke thickness (px)
           .StrokeOpacity(0.35)                   // 35 % opaque stroke
           .Fill(Color.LightYellow);              // fill colour

        // 3. Save the SVG file
        doc.Save("RectangleWithTransparentStroke.svg");
        Console.WriteLine("SVG file created.");
    }
}
