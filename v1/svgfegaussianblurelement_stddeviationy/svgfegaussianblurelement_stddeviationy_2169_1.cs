using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (required to own the element)
        var doc = new SVGDocument();

        // 2. Create a Gaussian‑blur filter primitive
        var blur = new SVGFEGaussianBlurElement(doc);

        // 3. Set the blur radii: 6 px horizontally, 2 px vertically
        blur.SetStdDeviation(6f, 2f);

        // 4. Read the Y component via StdDeviationY
        //    The property returns an SVGAnimatedNumber.
        var stdDevY = blur.StdDeviationY;   // type: SVGAnimatedNumber

        // 5. The actual numeric value is stored in the BaseVal of the animated number.
        //    (BaseVal is part of SVGAnimatedNumber – it holds the current value.)
        Console.WriteLine($"Vertical stdDeviation (Y) = {stdDevY.BaseVal}");
    }
}
