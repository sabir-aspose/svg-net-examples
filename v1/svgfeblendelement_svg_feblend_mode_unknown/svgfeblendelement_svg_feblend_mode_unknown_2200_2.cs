using System;
using Aspose.Svg;
using Aspose.Svg.Filters;   // contains SVGFEBlendElement

class Program
{
    static void Main()
    {
        // Load an SVG that contains a <feBlend> element.
        // (Replace "sample.svg" with the path to your file.)
        var doc = new SVGDocument("sample.svg");

        // Get the first <feBlend> element in the document.
        // GetElementsByTagName returns a NodeList; we cast the first item.
        var blend = doc.GetElementsByTagName("feBlend")[0] as SVGFEBlendElement;
        if (blend == null)
        {
            Console.WriteLine("No <feBlend> element found.");
            return;
        }

        // The Mode property is an SVGAnimatedEnumeration.
        // Its BaseVal holds the actual ushort value.
        ushort currentMode = blend.Mode.BaseVal;

        // Compare with the UNKNOWN constant.
        if (currentMode == SVGFEBlendElement.SVG_FEBLEND_MODE_UNKNOWN)
        {
            Console.WriteLine("Blend mode is UNKNOWN – the attribute is missing or invalid.");
        }
        else
        {
            Console.WriteLine($"Blend mode value: {currentMode}");
        }
    }
}
