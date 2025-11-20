using System;
using Aspose.Svg;
using Aspose.Svg.Filters;   // contains SVGFEImageElement
using Aspose.Svg.Dom;       // for generic DOM handling

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a <filter> with an <feImage> primitive.
        var doc = new SVGDocument("filter-example.svg");

        // 2. Find the first <feImage> element inside the document.
        var feImage = (SVGFEImageElement)doc.GetElementsByTagName("feImage")[0];

        // 3. Access the Width property (SVGAnimatedLength).
        SVGAnimatedLength widthAnim = feImage.Width;

        // 4. The base (static) value of the width attribute.
        //    (SVGLength has a .Value property – this is the usual way to read it.)
        float widthValue = widthAnim.BaseVal.Value;

        Console.WriteLine($"<feImage> width attribute = {widthValue}");
    }
}
