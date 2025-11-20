using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM types
using Aspose.Svg.Dom.Svg;      // SVG element types

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SvgDocument("sample.svg");

        // 2. The root <svg> element implements ISVGFitToViewBox
        if (doc.RootElement is ISVGFitToViewBox fitToViewBox)
        {
            // 3. Read the viewBox attribute
            SVGAnimatedRect viewBox = fitToViewBox.ViewBox;
            Console.WriteLine($"viewBox = {viewBox.BaseVal.X}, {viewBox.BaseVal.Y}, " +
                              $"{viewBox.BaseVal.Width}, {viewBox.BaseVal.Height}");

            // 4. Read the preserveAspectRatio attribute
            var preserve = fitToViewBox.PreserveAspectRatio;
            Console.WriteLine($"preserveAspectRatio = Align:{preserve.BaseVal.Align}, " +
                              $"MeetOrSlice:{preserve.BaseVal.MeetOrSlice}");
        }
        else
        {
            Console.WriteLine("Root element does not implement ISVGFitToViewBox.");
        }
    }
}
