using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <feGaussianBlur> element.
        //    (Replace "sample.svg" with the path to your file.)
        var doc = new SVGDocument("sample.svg");

        // 2. Find the Gaussian‑blur filter primitive.
        //    Here we assume the element has id="myBlur".
        var blurElement = (SVGFEGaussianBlurElement)doc.GetElementById("myBlur");

        // 3. Read the X component of stdDeviation.
        //    StdDeviationX returns an SVGAnimatedNumber.
        //    The actual numeric value is stored in its BaseVal property.
        float stdDevX = blurElement.StdDeviationX.BaseVal;

        Console.WriteLine($"Horizontal blur (stdDeviationX) = {stdDevX}");
    }
}
