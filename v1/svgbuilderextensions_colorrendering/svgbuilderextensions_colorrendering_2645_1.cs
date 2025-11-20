using Aspose.Svg;
using Aspose.Svg.Builder;          // builder types and extension methods
using Aspose.Svg.Drawing;         // ColorRendering enum

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var svgDoc = new SvgDocument();

        // 2. Build a rectangle and set its colour‑rendering attribute
        svgDoc.RootElement()
              .AddRectangleBuilder(10, 20, 180, 100)   // x, y, width, height
              .Fill(Color.Blue)                        // fill colour (builder method)
              .ColorRendering(ColorRendering.OptimizeSpeed) // <-- our call
              .Build();                                 // finish the rectangle

        // 3. Save the result
        svgDoc.Save("rectangle.svg");
    }
}
