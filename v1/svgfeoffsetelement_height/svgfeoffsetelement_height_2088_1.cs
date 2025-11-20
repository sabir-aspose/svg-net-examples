using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // namespace that contains SVGFEOffsetElement

class Program
{
    static void Main()
    {
        // Load an existing SVG that contains an <feOffset> element
        var doc = new SvgDocument("sample.svg");

        // Find the first <feOffset> element in the document
        // (GetElementsByTagName returns a collection of generic SvgElement objects)
        var feOffset = doc.RootElement
                         .GetElementsByTagName("feOffset")[0] as SVGFEOffsetElement;

        if (feOffset == null)
        {
            Console.WriteLine("<feOffset> element not found.");
            return;
        }

        // Access the Height property – it is an SVGAnimatedLength
        SVGAnimatedLength height = feOffset.Height;

        // The SVGAnimatedLength can be inspected; here we simply write its base value.
        // (AnimVal and BaseVal are members of SVGAnimatedLength in Aspose.SVG.)
        Console.WriteLine($"<feOffset> height = {height.BaseVal.Value}{height.BaseVal.Unit}");
    }
}
