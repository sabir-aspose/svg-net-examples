using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains an <feBlend> element.
        var filterBuilder = new SVGFilterElementBuilder()
            .AddFeBlend(
                new SVGFEBlendElementBuilder()
                    .In1("SourceGraphic")          // first input
                    .In2("BackgroundImage")       // second input
                    .Mode(BlendMode.Multiply)     // <-- set the blending mode
                    .Result("blended"));          // name of the result

        // 3. Append the filter to the document.
        var filter = filterBuilder.Build();
        doc.RootElement.AppendChild(filter);

        // 4. Retrieve the <feBlend> element and read its Mode property.
        var feBlend = (SVGFEBlendElement)filter.FirstChild;   // the only child we added
        SVGAnimatedEnumeration modeEnum = feBlend.Mode;
        Console.WriteLine($"Blend mode set to: {modeEnum.BaseVal}"); // prints the enum value
    }
}
