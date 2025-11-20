using System;
using System.Drawing;                     // PointF
using Aspose.Svg;                         // SvgDocument
using Aspose.Svg.Rendering;               // GraphicContext, SvgRenderer
using Aspose.Svg.Rendering.Image;        // ImageRenderingOptions

class Program
{
    static void Main()
    {
        // 1. Load an SVG (any simple file – here we create an empty one)
        var svg = new SvgDocument();

        // 2. Prepare a raster device (PNG 200×100)
        var options = new ImageRenderingOptions { Width = 200, Height = 100 };
        var device = new Aspose.Svg.Rendering.Image.ImageDevice(options);

        // 3. Create a renderer and obtain its graphic context
        var renderer = new SvgRenderer(device);
        var gc = renderer.GraphicContext;

        // 4. Set font properties (optional – defaults are used otherwise)
        gc.FontSize = 24;                     // 24 pt
        // gc.Font = ... // you could assign a custom ITrueTypeFont here

        // 5. Render some text
        gc.StrokeText("Hello Aspose!", new PointF(10, 50));

        // 6. After drawing, read the TextInfo
        var textInfo = gc.TextInfo;               // <-- the property we are interested in
        Console.WriteLine($"Glyph count: {textInfo.GlyphInfos.Count}");

        // 7. Save the raster image (optional)
        device.Save("output.png");
    }
}
