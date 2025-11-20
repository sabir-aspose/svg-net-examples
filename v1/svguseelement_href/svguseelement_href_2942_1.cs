using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Define a simple rectangle that we will reuse.
        var rect = new SVGRectElementBuilder()
                        .X("10")
                        .Y("10")
                        .Width("80")
                        .Height("40")
                        .Fill("orange")
                        .Id("myRect")          // give it an id so it can be referenced
                        .Build();
        doc.RootElement.AppendChild(rect);

        // 3. Build a <use> element that references the rectangle via xlink:href.
        var use = new SVGUseElementBuilder()
                      .Href("#myRect")          // <-- sets the xlink:href attribute
                      .X("0")
                      .Y("0")
                      .Build();

        // 4. Add the <use> element to the document.
        doc.RootElement.AppendChild(use);

        // 5. Read back the href value (the getter).
        SVGAnimatedString hrefValue = use.Href;
        Console.WriteLine($"<use> references: {hrefValue.BaseVal}");

        // 6. Save the SVG (optional).
        doc.Save("output.svg");
    }
}
