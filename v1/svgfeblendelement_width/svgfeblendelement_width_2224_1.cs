using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // SVGFEBlendElement lives here
using Aspose.Svg.Dom;              // for Document traversal

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <filter> with an <feBlend> primitive
        var doc = new SVGDocument("sample.svg");

        // Find the first <feBlend> element in the document
        var feBlend = doc.GetElementsByTagName("feBlend")[0] as SVGFEBlendElement;
        if (feBlend == null)
        {
            Console.WriteLine("<feBlend> element not found.");
            return;
        }

        // Access the Width property – it is an SVGAnimatedLength
        SVGAnimatedLength widthAnim = feBlend.Width;

        // The animated length can be printed directly; ToString() is overridden
        Console.WriteLine($"<feBlend> width attribute = {widthAnim}");

        // If you need the concrete value (e.g. in pixels) you can use its BaseVal
        // (BaseVal is also an SVGLength; here we just show the string representation)
        Console.WriteLine($"Base value = {widthAnim.BaseVal}");
    }
}
