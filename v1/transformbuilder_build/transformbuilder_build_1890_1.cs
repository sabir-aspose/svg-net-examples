using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Builder;             // Contains TransformBuilder

class Program
{
    static void Main()
    {
        // 1. Create a new builder
        var builder = new TransformBuilder();

        // 2. Add the desired transforms (order matters)
        builder.Translate(50, 100)          // move 50 px right, 100 px down
               .Rotate(45)                  // rotate 45° around (0,0)
               .Scale(2, 2);                // double size on both axes

        // 3. Get the final attribute string
        string transformAttr = builder.Build();

        // 4. Use the string – for example, assign it to a rectangle
        var doc = new SvgDocument();
        var rect = new SvgRectangleElement(doc);
        rect.Width = 200;
        rect.Height = 100;
        rect.Transform = transformAttr;   // <-- the built string

        doc.Root.AppendChild(rect);
        doc.Save("output.svg");
    }
}
