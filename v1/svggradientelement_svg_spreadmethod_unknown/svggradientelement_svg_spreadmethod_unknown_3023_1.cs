using System;
using Aspose.Svg;
using Aspose.Svg.Dom;               // SVG DOM classes
using Aspose.Svg.DataTypes;        // SVGAnimatedEnumeration

class Program
{
    static void Main()
    {
        // Load an SVG document that contains a gradient.
        // (Replace the path with your own file.)
        var doc = new SVGDocument("gradient.svg");

        // Find the first <linearGradient> element.
        var gradient = (SVGGradientElement)doc.RootElement
                                 .GetElementsByTagName("linearGradient")[0];

        // The SpreadMethod property is an SVGAnimatedEnumeration.
        SVGAnimatedEnumeration spread = gradient.SpreadMethod;

        // Print the current spread method (calls ToString()).
        Console.WriteLine($"SpreadMethod = {spread}");

        // Compare the underlying numeric value with the UNKNOWN constant.
        // The numeric value is stored in the BaseVal property of SVGAnimatedEnumeration.
        // (BaseVal is part of the SVGAnimatedEnumeration type in Aspose.SVG.)
        if (spread.BaseVal == SVGGradientElement.SVG_SPREADMETHOD_UNKNOWN)
        {
            Console.WriteLine("The spreadMethod attribute is unknown or invalid.");
        }
        else
        {
            Console.WriteLine("The spreadMethod attribute has a valid predefined value.");
        }
    }
}
