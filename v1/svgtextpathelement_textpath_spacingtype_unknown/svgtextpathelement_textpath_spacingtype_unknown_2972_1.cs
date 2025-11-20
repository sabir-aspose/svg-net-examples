using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace with your own file)
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first <textPath> element
        var textPath = doc.GetElementsByTagName("textPath")[0] as SVGTextPathElement;
        if (textPath == null)
        {
            Console.WriteLine("No <textPath> element found.");
            return;
        }

        // 3. The Spacing property is an SVGAnimatedEnumeration.
        //    Its BaseVal holds the actual ushort value.
        ushort spacingValue = textPath.Spacing.BaseVal;

        // 4. Compare with the UNKNOWN sentinel
        if (spacingValue == SVGTextPathElement.TEXTPATH_SPACINGTYPE_UNKNOWN)
        {
            Console.WriteLine("Spacing attribute is missing or contains an invalid value.");
        }
        else if (spacingValue == SVGTextPathElement.TEXTPATH_SPACINGTYPE_AUTO)
        {
            Console.WriteLine("Spacing is set to 'auto'.");
        }
        else if (spacingValue == SVGTextPathElement.TEXTPATH_SPACINGTYPE_EXACT)
        {
            Console.WriteLine("Spacing is set to 'exact'.");
        }
    }
}
