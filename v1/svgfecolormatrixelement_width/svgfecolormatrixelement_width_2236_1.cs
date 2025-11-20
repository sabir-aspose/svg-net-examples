using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Filters;            // SVGFEColorMatrixElement
using Aspose.Svg.Dom;                // For DOM navigation (if needed)

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains a <feColorMatrix> filter.
        //    (Replace "sample.svg" with the path to your SVG.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // 2. Find the first <feColorMatrix> element in the document.
        //    The DOM navigation methods (e.g., GetElementsByTagName) are part of Aspose.SVG,
        //    but the only API we rely on here is the cast to SVGFEColorMatrixElement.
        var feColorMatrix = (SVGFEColorMatrixElement)doc.RootElement
                                    .GetElementsByTagName("feColorMatrix")[0];

        // 3. Read the Width attribute.
        SVGAnimatedLength width = feColorMatrix.Width;

        // The SVGAnimatedLength object contains the current (base) value.
        // The property `BaseVal` is part of the SVGAnimatedLength type,
        // so we can safely access its numeric value.
        Console.WriteLine($"<feColorMatrix> width = {width.BaseVal.Value} {width.BaseVal.UnitType}");
    }
}
