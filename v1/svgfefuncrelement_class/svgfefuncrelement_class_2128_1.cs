using System;
using Aspose.Svg;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Load an SVG that contains a filter with <feFuncR>.
        //    (Replace "sample.svg" with the path to your file.)
        using (var document = new SVGDocument("sample.svg"))
        {
            // 2. Find the first <feFuncR> element in the document.
            var funcR = document.RootElement
                               .GetElementsByTagName("feFuncR")[0] 
                               as SVGFEFuncRElement;

            if (funcR == null)
            {
                Console.WriteLine("<feFuncR> element not found.");
                return;
            }

            // 3. Read the read‑only Amplitude property.
            //    The property returns an SVGAnimatedNumber; we read its base value.
            var amplitude = funcR.Amplitude.BaseVal.Value;
            Console.WriteLine($"Amplitude of <feFuncR>: {amplitude}");
        }
    }
}
