using System;
using Aspose.Svg;                 // Core Aspose.SVG namespace
using Aspose.Svg.Dom;            // DOM classes (SVGDocument, SVGSVGElement)
using Aspose.Svg.DataTypes;      // SVGPoint, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG file (any valid SVG will do)
        SVGDocument doc = new SVGDocument("sample.svg");

        // 2. The root element of the document is the outermost <svg>
        SVGSVGElement rootSvg = doc.RootElement as SVGSVGElement;

        // 3. Read the current translation that reflects the user’s zoom
        SVGPoint currentTranslate = rootSvg.CurrentTranslate;   // ← the API element

        // 4. The SVGPoint contains X and Y coordinates (translation amounts)
        Console.WriteLine($"Current translate – X: {currentTranslate.X}, Y: {currentTranslate.Y}");
    }
}
