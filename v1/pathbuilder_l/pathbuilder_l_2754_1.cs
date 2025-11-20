using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a PathBuilder and start a new sub‑path at (10,10)
        PathBuilder builder = new PathBuilder()
                                   .M(10, 10)   // MoveTo (absolute)
                                   .L(80, 10)   // LineTo (absolute) – horizontal line
                                   .L(80, 80)   // LineTo (absolute) – vertical line
                                   .L(10, 80)   // LineTo (absolute) – back left
                                   .Z();        // ClosePath

        // 2. Get the final SVG path data string
        string pathData = builder.Build();

        // 3. Create an SVG document and add a <path> element that uses the data
        var document = new SvgDocument();
        var pathElement = new SvgPath
        {
            D = pathData,                     // set the "d" attribute
            Fill = new SvgPaint("none"),      // no fill
            Stroke = new SvgPaint("black"),   // black stroke
            StrokeWidth = new SvgLength(2)    // 2‑pixel stroke width
        };

        document.RootElement.AppendChild(pathElement);

        // 4. Save the SVG file (or stream)
        document.Save("rectangle.svg");
        Console.WriteLine("SVG saved – path data: " + pathData);
    }
}
