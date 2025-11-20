using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a PathBuilder and start a new sub‑path at (10,10)
        var pb = new PathBuilder()
                     .M(10, 10)          // MoveTo absolute
                     .Vr(30)             // vertical line down 30 units (relative)
                     .Vr(-15)            // vertical line up 15 units (relative)
                     .Z();               // close the path

        // 2. Build the SVG path data string
        string pathData = pb.Build();   // e.g. "M10 10v30v-15z"

        // 3. Create an SVG document and add a <path> element that uses the data
        var doc = new SvgDocument();
        var path = new SvgPath
        {
            D = pathData,
            Stroke = new SvgPaint("black"),
            Fill = new SvgPaint("none")
        };
        doc.Root.AppendChild(path);

        // 4. Save the SVG (optional – just to see the result)
        doc.Save("vertical_line.svg");
        Console.WriteLine($"Path data: {pathData}");
    }
}
