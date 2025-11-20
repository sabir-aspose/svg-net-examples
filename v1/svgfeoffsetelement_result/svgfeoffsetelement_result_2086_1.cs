using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // Load an SVG file that contains a filter with an <feOffset> element.
        // Example fragment inside the file:
        // <filter id="myFilter">
        //     <feOffset in="SourceAlpha" dx="5" dy="5" result="offsetResult"/>
        // </filter>
        SVGDocument doc = new SVGDocument("filter.svg");

        // Locate the first <feOffset> element in the document.
        // (GetElementsByTagName returns a collection of generic SVGElement objects.)
        SVGFEOffsetElement offset = (SVGFEOffsetElement)doc.RootElement
                                            .GetElementsByTagName("feOffset")[0];

        // Read the 'result' attribute via the Result property.
        SVGAnimatedString resultName = offset.Result;

        // The SVGAnimatedString itself is an object; its BaseVal holds the actual string.
        // (BaseVal is part of the SVGAnimatedString type in Aspose.SVG.)
        Console.WriteLine($"The <feOffset> primitive writes its output to: {resultName.BaseVal}");
    }
}
