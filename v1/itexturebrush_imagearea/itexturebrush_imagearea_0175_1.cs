using System;
using System.Drawing;                     // RectangleF
using Aspose.Svg;
using Aspose.Svg.Drawing;

class Program
{
    static void Main()
    {
        // 1. Load any image file (PNG, JPEG, …) into a byte[].
        byte[] imgBytes = System.IO.File.ReadAllBytes("sample.png");

        // 2. Create a texture brush from the image bytes.
        IDrawingFactory factory = new DrawingFactory();
        ITextureBrush texBrush = factory.CreateTextureBrush(imgBytes);

        // 3. Inspect the ImageArea – should be RectangleF.Empty (whole image).
        RectangleF area = texBrush.ImageArea;
        Console.WriteLine($"ImageArea: X={area.X}, Y={area.Y}, W={area.Width}, H={area.Height}");

        // 4. Build a tiny SVG document and fill a rectangle with the brush.
        var svgDoc = new SvgDocument();
        var root = svgDoc.RootElement;
        var rect = root.CreateElement("rect");
        rect.SetAttribute("x", "0");
        rect.SetAttribute("y", "0");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "200");
        rect.SetAttribute("fill", "url(#texBrush)");
        root.AppendChild(rect);

        // Register the brush as a resource with an id.
        svgDoc.Resources.Add("texBrush", texBrush);

        // 5. Save the SVG.
        svgDoc.Save("output.svg");
        Console.WriteLine("SVG saved as output.svg");
    }
}
