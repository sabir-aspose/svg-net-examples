using System;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGComponentTransferFunctionElement

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feFuncR> element.
        // (Replace "sample.svg" with the path to your file.)
        SvgDocument doc = new SvgDocument("sample.svg");

        // Find the first <feFuncR> element in the document.
        // The DOM API provides GetElementsByTagName – it returns a NodeList.
        var funcR = (SVGComponentTransferFunctionElement)
                    doc.GetElementsByTagName("feFuncR")[0];

        // The 'type' attribute is exposed as an SVGAnimatedEnumeration.
        // Its current (base) value is a ushort.
        ushort currentType = funcR.Type.BaseVal;

        // Compare with the UNKNOWN sentinel.
        if (currentType == SVGComponentTransferFunctionElement.SVG_FECOMPONENTTRANSFER_TYPE_UNKNOWN)
        {
            Console.WriteLine("The <feFuncR> element has an unrecognised 'type' value.");
        }
        else
        {
            Console.WriteLine($"The <feFuncR> element type is recognised (value = {currentType}).");
        }
    }
}
