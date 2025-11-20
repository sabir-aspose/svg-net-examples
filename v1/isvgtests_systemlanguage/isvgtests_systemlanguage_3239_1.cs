using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Build a simple <rect> element and set its systemLanguage attribute.
        var rectBuilder = new SvgRectElementBuilder()
                              .X(10).Y(20)
                              .Width(100).Height(50)
                              .SystemLanguage("en,fr-CA");   // <-- uses SVGBuilderExtensions.SystemLanguage

        // 2. Create an SVG document and add the rectangle.
        var doc = new SVGDocument();
        doc.RootElement.AppendChild(rectBuilder.Build());

        // 3. Retrieve the element as ISVGTests to read the attribute.
        ISVGTests testable = doc.RootElement.FirstChild as ISVGTests;
        if (testable != null)
        {
            SVGStringList langs = testable.SystemLanguage;   // read the list
            Console.WriteLine("systemLanguage values:");
            foreach (string lang in langs)
                Console.WriteLine($"  {lang}");
        }
        else
        {
            Console.WriteLine("Element does not implement ISVGTests.");
        }
    }
}
