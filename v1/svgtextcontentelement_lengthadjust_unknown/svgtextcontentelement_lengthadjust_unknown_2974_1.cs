using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. SVG source – the lengthAdjust attribute is set to an unknown value "foo"
        const string svgContent = @"
        <svg xmlns='http://www.w3.org/2000/svg' width='200' height='50'>
            <text x='10' y='30' lengthAdjust='foo' textLength='180'>Hello world</text>
        </svg>";

        // 2. Load the document from the string
        using (var doc = new SVGDocument())
        {
            doc.LoadSvg(svgContent);

            // 3. Find the first <text> element (it implements SVGTextContentElement)
            var textElement = doc.RootElement.GetElementsByTagName("text")[0] as SVGTextContentElement;
            if (textElement == null)
            {
                Console.WriteLine("No <text> element found.");
                return;
            }

            // 4. Access the animated enumeration that represents lengthAdjust
            SVGAnimatedEnumeration lengthAdjustAnim = textElement.LengthAdjust;

            // 5. The actual numeric value is stored in the BaseVal property of SVGAnimatedEnumeration
            //    (BaseVal is of type ushort).  Compare it with the UNKNOWN constant.
            ushort currentValue = lengthAdjustAnim.BaseVal;

            if (currentValue == SVGTextContentElement.LENGTHADJUST_UNKNOWN)
            {
                Console.WriteLine("The lengthAdjust attribute has an unknown/invalid value.");
            }
            else
            {
                Console.WriteLine($"The lengthAdjust attribute is set to a known value: {currentValue}");
            }
        }
    }
}
