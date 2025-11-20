using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // PathBuilder lives here

class Program
{
    static void Main()
    {
        // 1️⃣ Create a PathBuilder and compose the path commands
        var builder = new PathBuilder()
            .M(10, 10)          // Move to (10,10)
            .L(100, 10)         // Line to (100,10)
            .L(100, 80)         // Line to (100,80)
            .L(10, 80)          // Line to (10,80)
            .Z();               // Close the path (back to start)

        // 2️⃣ Get the SVG path‑data string
        string pathData = builder.Build();

        // 3️⃣ Create an SVG document and add a <path> element that uses the data
        var document = new SvgDocument();
        var path = new SvgPath
        {
            D = pathData,                     // assign the built string
            Fill = new SvgPaintServer("lightblue"),
            Stroke = new SvgPaintServer("black"),
            StrokeWidth = 2
        };
        document.Root.Children.Add(path);

        // 4️⃣ Save the SVG (optional – just to see the result)
        document.Save("rectangle.svg");
        Console.WriteLine("Path data: " + pathData);
    }
}
