using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Builder;

class PatternUnitsDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. <defs> container for reusable definitions (patterns, gradients, …)
        var defs = doc.CreateElement<SvgDefsElement>();
        doc.RootElement.AppendChild(defs);

        // 3. Build a <pattern> element.
        //    – Use ObjectBoundingBox for patternUnits (the pattern size is relative to the shape that uses it).
        //    – Give the pattern an id so it can be referenced.
        var patternBuilder = new SVGPatternElementBuilder()
                                 .PatternUnits(CoordinateUnits.ObjectBoundingBox)   // ← the API we are demonstrating
                                 .PatternContentUnits(CoordinateUnits.UserSpaceOnUse); // optional, but common

        // Build the actual SVGPatternElement instance.
        SVGPatternElement pattern = patternBuilder.Build();
        pattern.Id = "myPattern";

        // 4. Add simple content to the pattern – a red 10×10 rectangle.
        var rectInPattern = doc.CreateElement<SvgRectElement>();
        rectInPattern.X = 0;
        rectInPattern.Y = 0;
        rectInPattern.Width = 10;
        rectInPattern.Height = 10;
        rectInPattern.Fill = new SvgPaintServer("red");
        pattern.AppendChild(rectInPattern);

        // 5. Insert the pattern into <defs>.
        defs.AppendChild(pattern);

        // 6. Create a shape that uses the pattern as its fill.
        var rect = doc.CreateElement<SvgRectElement>();
        rect.X = 20;
        rect.Y = 20;
        rect.Width = 200;
        rect.Height = 100;
        rect.Fill = new SvgPaintServer("url(#myPattern)");
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG (optional – just to see the result).
        doc.Save("PatternUnitsDemo.svg");
    }
}
