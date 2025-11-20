using System;
using Aspose.Svg;
using Aspose.Svg.Dom;          // SVG DOM classes
using Aspose.Svg.Dom.Svg;      // concrete SVG element classes

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // 2. Find the first element that implements ISVGTests.
        //    Here we look for a <pattern> element, which implements ISVGTests.
        SVGPatternElement pattern = doc.GetElementsByTagName("pattern")[0] as SVGPatternElement;
        if (pattern == null)
        {
            Console.WriteLine("No <pattern> element found.");
            return;
        }

        // 3. Access the RequiredFeatures property (ISVGTests.RequiredFeatures)
        SVGStringList features = pattern.RequiredFeatures;

        // 4. Output the collected feature URIs
        Console.WriteLine("requiredFeatures for the <pattern> element:");
        if (features.Count == 0)
        {
            Console.WriteLine("  (none)");
        }
        else
        {
            for (int i = 0; i < features.Count; i++)
            {
                Console.WriteLine($"  {features[i]}");
            }
        }
    }
}
