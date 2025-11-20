using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGAnimatedLength lives here

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any simple SVG will do)
        var doc = new SVGDocument("sample.svg");

        // 2. The root <svg> element exposes its size as SVGAnimatedLength objects
        //    (Width and Height are of type SVGAnimatedLength)
        SVGAnimatedLength width  = doc.RootElement.Width;
        SVGAnimatedLength height = doc.RootElement.Height;

        // 3. Convert the animated length objects to their string representation
        string widthStr  = width.ToString();   // e.g. "800px"
        string heightStr = height.ToString();  // e.g. "600px"

        // 4. Output the results
        Console.WriteLine($"SVG size – width: {widthStr}, height: {heightStr}");
    }
}
