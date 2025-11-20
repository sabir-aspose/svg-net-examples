using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;          // for Document, SVGRectElement, etc.
using Aspose.Svg.Dom.Svg;     // for SVGPatternElement, etc.

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new Document();

        // 2. Build a <pattern> element (10 × 10 user‑space units)
        var patternBuilder = new SVGPatternElementBuilder()
                                 .PatternUnits(CoordinateUnits.UserSpaceOnUse)          // pattern’s x, y, width, height are in user space
                                 .PatternContentUnits(CoordinateUnits.ObjectBoundingBox); // contents are sized relative to the object that uses the pattern

        // 3. Build the pattern element and give it an id
        SVGPatternElement pattern = (SVGPatternElement)patternBuilder.Build(doc);
        pattern.Id = "myPattern";

        // 4. Define the visual content of the pattern – a simple red rectangle
        var rect = new SVGRectElement(doc)
        {
            X = new SVGLength(0),
            Y = new SVGLength(0),
            Width = new SVGLength(10),
            Height = new SVGLength(10),
            Fill = new SVGPaint("red")
        };
        pattern.AppendChild(rect);

        // 5. Add the pattern to the <defs> section of the document
        var defs = doc.RootElement.GetOrCreateDefs();
        defs.AppendChild(pattern);

        // 6. Use the pattern to fill a larger rectangle
        var bigRect = new SVGRectElement(doc)
        {
            X = new SVGLength(0),
            Y = new SVGLength(0),
            Width = new SVGLength(200),
            Height = new SVGLength(100),
            Fill = new SVGPaint("url(#myPattern)")
        };
        doc.RootElement.AppendChild(bigRect);

        // 7. Save the SVG
        doc.Save("PatternExample.svg");
    }
}
