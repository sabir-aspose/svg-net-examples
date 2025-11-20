using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;          // contains SVGAnimatedRect

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <rect> element.
        // (Replace "sample.svg" with the path to your SVG file.)
        var document = new SvgDocument("sample.svg");

        // 2. Find the first <rect> element in the document.
        // The DOM API returns an SvgRectElement; its AnimatedRect property
        // is of type SVGAnimatedRect.
        var rectElement = document.Root
                                 .GetElementsByTagName("rect")[0] as SvgRectElement;

        // 3. Obtain the animated rectangle value.
        SVGAnimatedRect animatedRect = rectElement?.AnimatedRect;

        if (animatedRect != null)
        {
            // 4. Use ToString() to get a readable description.
            string description = animatedRect.ToString();

            Console.WriteLine("Animated rectangle: " + description);
        }
        else
        {
            Console.WriteLine("No <rect> element found or AnimatedRect is null.");
        }
    }
}
