using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create an empty SVG document
var doc = new SVGDocument();

// 2. Build a <pattern> element
//    – pattern size 20×20 user‑space units
//    – patternUnits = userSpaceOnUse
var pattern = new SVGPatternElementBuilder()
    .X(0).Y(0)
    .Width(20).Height(20)
    .PatternUnits(CoordinateUnits.UserSpaceOnUse)   // <-- set patternUnits
    .PatternContentUnits(CoordinateUnits.ObjectBoundingBox)
    // simple content: a small red rectangle inside the pattern
    .AddRect()
        .X(0).Y(0).Width(1).Height(1)
        .Fill("red")
    .Parent()   // return to the pattern builder
    .Build(doc);   // attach the pattern to the document

// 3. Create a shape that uses the pattern as fill
var rect = new SVGRectElement(doc)
{
    X = new SVGAnimatedLength(0),
    Y = new SVGAnimatedLength(0),
    Width = new SVGAnimatedLength(200),
    Height = new SVGAnimatedLength(100),
    Fill = new SVGAnimatedString($"url(#{pattern.Id})")   // reference the pattern
};
doc.RootElement.AppendChild(rect);

// 4. (Optional) Read back the value that was set
SVGAnimatedEnumeration units = pattern.PatternUnits;
System.Console.WriteLine($"patternUnits = {units.BaseVal}");   // prints 1 (userSpaceOnUse)

// 5. Save the SVG (or render, etc.)
doc.Save("pattern-example.svg");
