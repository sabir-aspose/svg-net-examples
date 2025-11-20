using Aspose.Svg;
using Aspose.Svg.Builder;          // fluent‑builder types
using Aspose.Svg.DataTypes;        // TextOrientation enum

// 1. Create a new SVG document.
var svgDoc = new SvgDocument();

// 2. Build a <text> element with vertical glyph orientation.
var textBuilder = new SvgTextBuilder()
    .Content("Vertical text")                     // set the text string
    .FontFamily("Arial")                          // optional – set a font
    .GlyphOrientationVertical(TextOrientation.Rtl); // ← the call we are interested in

// 3. Append the built element to the document.
svgDoc.Root.AppendChild(textBuilder.Build());

// 4. Save the result.
svgDoc.Save("vertical-glyph.svg");
