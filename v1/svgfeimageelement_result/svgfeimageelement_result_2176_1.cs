using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG that contains a filter with an <feImage> primitive.
        // Example snippet inside the SVG:
        // <filter id="myFilter">
        //     <feImage href="logo.png" result="imgOut"/>
        // </filter>
        var doc = new SVGDocument("sample.svg");

        // Find the first <filter> element.
        var filter = (SVGFilterElement)doc.RootElement.GetElementsByTagName("filter")[0];

        // Find the first <feImage> element inside that filter.
        var feImage = (SVGFEImageElement)filter.GetElementsByTagName("feImage")[0];

        // Read the 'result' attribute via the Result property.
        SVGAnimatedString result = feImage.Result;

        // The animated string can have a base (static) value.
        Console.WriteLine($"<feImage> result attribute = '{result.BaseVal}'");
    }
}
