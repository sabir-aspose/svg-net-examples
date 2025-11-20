using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create a new SVG document (empty root <svg> element)
var doc = new SVGDocument();

// 2. Build a <pattern> element
var patternBuilder = new SVGPatternElementBuilder()
    .PatternUnits(CoordinateUnits.ObjectBoundingBox)      // patternUnits="objectBoundingBox"
    .PatternContentUnits(CoordinateUnits.UserSpaceOnUse); // patternContentUnits="userSpaceOnUse"

// 3. Obtain the constructed pattern element
SVGPatternElement pattern = patternBuilder.Build();

// 4. Give the pattern an id so it can be referenced
pattern.Id = "myPattern";

// 5. Add some simple graphics to the pattern (a red rectangle)
var rect = new SVGRectElement(doc)
{
    X = 0, Y = 0, Width = 10, Height = 10,
    Fill = new SVGPaint("red")
};
pattern.AppendChild(rect);

// 6. Append the pattern to the document’s <defs> section
var defs = doc.RootElement.GetOrCreateDefs();
defs.AppendChild(pattern);

// 7. Use the pattern as a fill for another shape (a larger blue rectangle)
var bigRect = new SVGRectElement(doc)
{
    X = 0, Y = 0, Width = 200, Height = 200,
    Fill = new SVGPaint("url(#myPattern)")
};
doc.RootElement.AppendChild(bigRect);

// 8. Save the SVG (optional)
doc.Save("PatternExample.svg");
