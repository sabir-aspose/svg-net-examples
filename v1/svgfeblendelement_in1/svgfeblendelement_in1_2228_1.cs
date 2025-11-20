using System;
using System.Linq;
using Aspose.Svg;
using Aspose.Svg.Filters;          // contains SVGFEBlendElement
using Aspose.Svg.DataTypes;        // contains SVGAnimatedString

class Program
{
    static void Main()
    {
        // Load an existing SVG that contains an <feBlend> element
        var doc = new SVGDocument("sample.svg");

        // Find the first <feBlend> element in the document
        var blend = doc.GetElementsByTagName("feBlend")
                       .OfType<SVGFEBlendElement>()
                       .FirstOrDefault();

        if (blend != null)
        {
            // In1 is an SVGAnimatedString representing the 'in' attribute
            SVGAnimatedString in1 = blend.In1;

            // The ToString() of SVGAnimatedString returns the attribute value
            Console.WriteLine($"<feBlend> In1 attribute = {in1}");
        }
        else
        {
            Console.WriteLine("No <feBlend> element found in the SVG.");
        }
    }
}
