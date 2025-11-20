using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // for SVGDocument
using Aspose.Svg.Dom.Svg;      // for SVGAnimatedRect

class Program
{
    static void Main()
    {
        // Load an SVG file (any file that contains a <svg> element with viewBox)
        using (var document = new SVGDocument("sample.svg"))
        {
            // The root <svg> element implements ISVGFitToViewBox
            var root = document.RootElement;               // SVGSVGElement
            var fitToViewBox = (ISVGFitToViewBox)root;

            // Get the animated viewBox rectangle
            SVGAnimatedRect animatedRect = fitToViewBox.ViewBox;

            // The base (static) value holds the actual numbers
            var rect = animatedRect.BaseVal;

            Console.WriteLine("viewBox:");
            Console.WriteLine($"  minX   = {rect.X}");
            Console.WriteLine($"  minY   = {rect.Y}");
            Console.WriteLine($"  width  = {rect.Width}");
            Console.WriteLine($"  height = {rect.Height}");
        }
    }
}
