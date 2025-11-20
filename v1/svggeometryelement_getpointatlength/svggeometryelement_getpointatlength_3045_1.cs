using System;
using Aspose.Svg;          // Core SVG classes
using Aspose.Svg.Drawing; // For Length/Unit if needed (not required here)

class Program
{
    static void Main()
    {
        // Assume we already have an SVG document loaded and a geometry element.
        // For illustration we obtain the first <path> element.
        SvgDocument doc = new SvgDocument("sample.svg");          // load an SVG file
        SVGGeometryElement geometry = (SVGGeometryElement)doc
                                          .GetElementsByTagName("path")[0];

        // 1. Get the total length of the path.
        float totalLength = geometry.GetTotalLength();
        Console.WriteLine($"Total length = {totalLength}");

        // 2. Ask for the point that lies halfway along the path.
        float halfWay = totalLength / 2f;
        SVGPoint midPoint = geometry.GetPointAtLength(halfWay);

        // 3. Output the coordinates.
        Console.WriteLine($"Mid‑point at distance {halfWay}: " +
                          $"x = {midPoint.X}, y = {midPoint.Y}");
    }
}
