using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFECompositeElement

class Program
{
    static void Main()
    {
        // 1. Load an SVG document that contains a <filter> with <feComposite>.
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <feComposite> element.
        //    (You can also use GetElementById if the element has an id attribute.)
        var feComposite = doc.RootElement
                             .GetElementsByTagName("feComposite")[0] as SVGFECompositeElement;

        if (feComposite == null)
        {
            Console.WriteLine("<feComposite> element not found.");
            return;
        }

        // 3. Access the Height property – it returns an SVGAnimatedLength.
        SVGAnimatedLength heightAnim = feComposite.Height;

        // 4. The animated length has a BaseVal that holds the actual length value.
        //    (BaseVal is part of SVGAnimatedLength in Aspose.SVG.)
        var heightValue = heightAnim.BaseVal.Value;   // e.g., 200.0
        var heightUnit  = heightAnim.BaseVal.UnitType; // e.g., LengthType.Px

        // 5. Output the result.
        Console.WriteLine($"<feComposite> height = {heightValue}{heightUnit}");
    }
}
