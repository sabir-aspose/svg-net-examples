using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGAnimatedEnumeration lives here

class Program
{
    static void Main()
    {
        // 1. Load a tiny SVG that contains an attribute that is an enumeration.
        //    The "visibility" attribute is defined as an enumeration (visible|hidden|collapse).
        const string svgContent = @"<svg xmlns='http://www.w3.org/2000/svg' width='100' height='100'>
                                        <rect width='100' height='100' fill='orange' visibility='visible'/>
                                    </svg>";

        using (var document = new SvgDocument())
        {
            document.LoadSvg(svgContent);

            // 2. Get the <rect> element.
            var rect = document.RootElement.GetElementsByTagName("rect")[0];

            // 3. Retrieve the animated enumeration for the "visibility" attribute.
            //    The property type is SVGAnimatedEnumeration.
            var visibility = (SVGAnimatedEnumeration)rect.GetAttributeObject("visibility");

            // 4. Show the current (static) value.
            Console.WriteLine($"BaseVal (numeric): {visibility.BaseVal}");
            Console.WriteLine($"BaseVal (as string): {visibility.ToString()}");

            // 5. Change the static value – e.g., hide the rectangle.
            //    The numeric code for "hidden" is 2 in the SVG spec (0 = visible, 1 = hidden, 2 = collapse).
            visibility.BaseVal = 1;   // hidden

            // 6. Because no animation is active, AnimVal mirrors BaseVal.
            Console.WriteLine($"AnimVal after change: {visibility.AnimVal}");

            // 7. Clean‑up.
            visibility.Dispose();
        }
    }
}
