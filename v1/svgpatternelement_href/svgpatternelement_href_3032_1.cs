using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SvgDocument();

        // 2. Define a base pattern that will be referenced later
        var basePattern = new SVGPatternElementBuilder()
            .PatternContentUnits("objectBoundingBox")
            .Build();                     // Build() creates the SVGPatternElement
        basePattern.Id = "basePattern";
        doc.RootElement.AppendChild(basePattern);

        // 3. Create a second pattern that inherits from the base pattern
        var derivedPattern = new SVGPatternElementBuilder()
            .Href("#basePattern")          // <-- sets xlink:href attribute
            .Build();
        derivedPattern.Id = "derivedPattern";
        doc.RootElement.AppendChild(derivedPattern);

        // 4. Access the Href property of the derived pattern
        SVGPatternElement patternElem = derivedPattern as SVGPatternElement;
        Console.WriteLine("Derived pattern href = " + patternElem.Href.BaseVal);

        // 5. Save the SVG (optional)
        doc.Save("patterns.svg");
    }
}
