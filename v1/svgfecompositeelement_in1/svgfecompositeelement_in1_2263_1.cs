using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that already contains a filter.
        //    (Replace the path with your own SVG file.)
        var doc = new SVGDocument(@"filter-example.svg");

        // 2. Locate the first <feComposite> element inside the document.
        //    The DOM API lets us query by tag name.
        var feComposite = (SVGFECompositeElement)doc.GetElementsByTagName("feComposite")[0];

        // 3. Access the In1 property – it is an SVGAnimatedString.
        SVGAnimatedString in1 = feComposite.In1;

        // 4. The actual string value is stored in the BaseVal of the animated string.
        //    (BaseVal is the static value; AnimVal would contain the animated value.)
        string inputName = in1.BaseVal;

        Console.WriteLine($"<feComposite> uses In1 = \"{inputName}\"");
    }
}
