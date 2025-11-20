using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with an <feBlend> element.
        //    (The SVG file can be any you have – here we assume it is "sample.svg".)
        var document = new SVGDocument("sample.svg");

        // 2. Find the first <filter> element in the document.
        var filter = document.RootElement.GetElementsByTagName("filter")[0] as SVGFilterElement;

        // 3. Inside that filter, locate the first <feBlend> primitive.
        var blend = filter.GetElementsByTagName("feBlend")[0] as SVGFEBlendElement;

        // 4. Read the value of the 'result' attribute via the Result property.
        //    Result is an SVGAnimatedString – calling ToString() returns the name.
        string blendResultName = blend.Result.ToString();

        Console.WriteLine($"<feBlend> result name: {blendResultName}");
    }
}
