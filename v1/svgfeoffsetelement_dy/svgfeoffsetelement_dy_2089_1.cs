using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.DataTypes;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a filter with <feOffset>.
        //    (Replace "sample.svg" with the path to your file.)
        using (SvgDocument doc = new SvgDocument("sample.svg"))
        {
            // 2. Find the first <feOffset> element in the document.
            //    Aspose.SVG exposes the DOM – we can query by tag name.
            var feOffset = (SVGFEOffsetElement)doc.GetElementsByTagName("feOffset")[0];

            // 3. Read the animated 'dy' value.
            SVGAnimatedNumber dyAnimated = feOffset.Dy;

            // 4. The current (base) value is stored in the AnimatedNumber's
            //    'BaseVal' property (inherited from SVGAnimatedNumber).
            //    The API documentation only guarantees the getter, so we
            //    simply output the object – its ToString() gives a readable form.
            Console.WriteLine($"<feOffset> dy = {dyAnimated}");
        }
    }
}
