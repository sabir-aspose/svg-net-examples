using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains ShapeRendering enum
using Aspose.Svg.Dom;              // SVG document model

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Create a rectangle element.
        var rect = doc.CreateElement<SvgRectElement>();
        rect.X = new SvgLength(10);
        rect.Y = new SvgLength(10);
        rect.Width  = new SvgLength(180);
        rect.Height = new SvgLength(80);
        rect.Fill   = new SvgPaint("lightblue");
        rect.Stroke = new SvgPaint("darkblue");
        rect.StrokeWidth = new SvgLength(2);

        // 3. Apply a shape‑rendering mode using the enum.
        //    The builder API exposes a property named ShapeRendering.
        rect.ShapeRendering = ShapeRendering.CrispEdges;   // ← enum usage

        // 4. Add the rectangle to the document and save.
        doc.RootElement.AppendChild(rect);
        doc.Write("shape-rendering-example.svg");
        Console.WriteLine("SVG saved – rectangle uses shape‑rendering=\"crispEdges\".");
    }
}
