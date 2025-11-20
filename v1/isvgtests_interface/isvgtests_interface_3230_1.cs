using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;   // contains SVGPatternElement, etc.

class Program
{
    static void Main()
    {
        // 1. Load an SVG document (replace the path with your own file)
        var doc = new SVGDocument("sample.svg");

        // 2. Locate a <pattern> element – it implements ISVGTests
        //    (you could also use GetElementsByTagName("clipPath") etc.)
        SVGPatternElement pattern = null;
        var nodeList = doc.GetElementsByTagName("pattern");
        if (nodeList.Length > 0)
            pattern = (SVGPatternElement)nodeList[0];

        if (pattern == null)
        {
            Console.WriteLine("No <pattern> element found.");
            return;
        }

        // 3. Cast to ISVGTests to read the test attributes
        ISVGTests tests = pattern as ISVGTests;
        Console.WriteLine("requiredFeatures : " + tests.RequiredFeatures);
        Console.WriteLine("requiredExtensions: " + tests.RequiredExtensions);
        Console.WriteLine("systemLanguage   : " + tests.SystemLanguage);
    }
}
