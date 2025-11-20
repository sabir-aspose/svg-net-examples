using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // concrete SVG element types

class Program
{
    static void Main()
    {
        // 1. Load an SVG file that contains an <image> element.
        //    (Replace "sample.svg" with the path to your file.)
        SVGDocument doc = new SVGDocument("sample.svg");

        // 2. Find the first <image> element.
        //    All SVG elements that support xlink:href implement ISVGURIReference.
        SVGImageElement image = doc.RootElement.GetElementsByTagName("image")[0] as SVGImageElement;

        // 3. Cast the element to ISVGURIReference to access the Href property.
        ISVGURIReference uriRef = image as ISVGURIReference;

        // 4. Read the animated string that holds the href value.
        //    The actual URI string is stored in the BaseVal of SVGAnimatedString.
        string hrefValue = uriRef.Href.BaseVal;   // BaseVal contains the current value

        Console.WriteLine($"The <image> element points to: {hrefValue}");
    }
}
