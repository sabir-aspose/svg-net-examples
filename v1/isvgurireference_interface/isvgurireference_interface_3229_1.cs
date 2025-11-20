using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // SVG element classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains an element with xlink:href
        var doc = new SVGDocument("example.svg");

        // 2. Get the first <image> element (any element that implements ISVGURIReference works)
        SVGImageElement image = (SVGImageElement)doc.GetElementsByTagName("image")[0];

        // 3. Cast the element to ISVGURIReference to access the Href property
        ISVGURIReference uriRef = image as ISVGURIReference;

        // 4. Read the xlink:href value
        SVGAnimatedString href = uriRef.Href;
        Console.WriteLine("xlink:href = " + href.BaseVal);   // BaseVal holds the actual string
    }
}
