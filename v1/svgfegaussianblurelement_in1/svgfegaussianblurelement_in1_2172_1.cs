using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that already contains a filter with <feGaussianBlur>.
        using (var document = new SVGDocument("sample.svg"))
        {
            // 2. Find the first <feGaussianBlur> element in the document.
            var blurElement = document.GetElementsByTagName("feGaussianBlur")[0]
                                   as SVGFEGaussianBlurElement;

            if (blurElement != null)
            {
                // 3. Read the value of the 'in' attribute via the In1 property.
                //    In1 is an SVGAnimatedString – its current (base) value is in BaseVal.
                string inputSource = blurElement.In1.BaseVal;

                Console.WriteLine($"The <feGaussianBlur> element uses input: '{inputSource}'");
            }
            else
            {
                Console.WriteLine("No <feGaussianBlur> element found.");
            }
        }
    }
}
