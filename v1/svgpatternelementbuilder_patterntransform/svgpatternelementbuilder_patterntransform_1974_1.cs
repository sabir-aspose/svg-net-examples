using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build a <pattern> element (40×40) and rotate it 45°
        var pattern = new SVGPatternElementBuilder()
            .PatternUnits(CoordinateUnits.UserSpaceOnUse)          // pattern coordinates are in user space
            .PatternContentUnits(CoordinateUnits.UserSpaceOnUse)   // content also uses user space
            .PatternTransform(t => t.Rotate(45))                  // <-- set patternTransform
            .Rect(0, 0, 40, 40)                                   // pattern’s background rectangle
            .Fill("#ffcc00")                                      // yellow fill
            .Build();                                              // returns SVGPatternElement

        // Add the pattern to the <defs> section
        var defs = doc.RootElement.AppendChild(new SVGDefsElementBuilder().Build());
        defs.AppendChild(pattern);

        // Use the pattern to fill a larger rectangle
        var rect = new SVGRectElementBuilder()
            .X(0).Y(0).Width(200).Height(200)
            .Fill($"url(#{pattern.Id})")   // reference the pattern by its generated Id
            .Build();

        doc.RootElement.AppendChild(rect);

        // Save the SVG
        doc.Save("PatternWithTransform.svg");
    }
}
