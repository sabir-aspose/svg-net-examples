using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains ColorMatrixOperation

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var svg = new SvgDocument();

        // 2. Define a <filter> with a color‑matrix operation (saturate)
        var filter = new SvgFilter
        {
            Id = "satFilter",
            // The builder API expects the operation enum – here we use Saturate
            ColorMatrixOperation = ColorMatrixOperation.Saturate,
            // Optional: amount of saturation (1 = original, 0 = greyscale)
            Saturation = 0.2f
        };
        svg.RootElement.AppendChild(filter);

        // 3. Create a rectangle that will be coloured by the filter
        var rect = new SvgRectangle
        {
            X = 10, Y = 10, Width = 180, Height = 100,
            Fill = new SvgColor("orange"),
            // Apply the filter we just created
            Filter = "url(#satFilter)"
        };
        svg.RootElement.AppendChild(rect);

        // 4. Save the SVG (or render it, etc.)
        svg.Save("colored_rect.svg");
        Console.WriteLine("SVG with ColorMatrixOperation.Saturate saved.");
    }
}
