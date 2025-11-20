using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains FillRule (Nonzero / Evenodd)
using Aspose.Svg.Drawing;         // contains FillRule (EvenOdd / Nonzero)

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build a simple self‑intersecting path.
        var pathBuilder = new PathBuilder(doc);
        pathBuilder.MoveTo(50, 10);
        pathBuilder.LineTo(150, 10);
        pathBuilder.LineTo(150, 110);
        pathBuilder.LineTo(50, 110);
        pathBuilder.ClosePath();               // rectangle
        pathBuilder.MoveTo(100, 30);            // inner triangle (creates overlap)
        pathBuilder.LineTo(130, 90);
        pathBuilder.LineTo(70, 90);
        pathBuilder.ClosePath();

        // 3. Apply the fill rule – here we use the *Evenodd* rule.
        //    The same enum value can be taken from either namespace.
        pathBuilder.FillRule = FillRule.Evenodd;   // Aspose.Svg.Builder.FillRule

        // 4. Add the path to the document and give it a fill colour.
        var path = pathBuilder.Build();
        path.Fill = new SolidColorBrush(Color.Black);
        doc.Root.Children.Add(path);

        // 5. Save the SVG file.
        doc.Save("filled_path.svg");

        Console.WriteLine($"SVG saved with FillRule = {pathBuilder.FillRule}");
    }
}
