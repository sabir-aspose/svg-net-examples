using System;
using Aspose.Svg;
using Aspose.Svg.LoadOptions;
using Aspose.Svg.Dom;

// 1. Load an existing SVG file (or create a new one)
SvgDocument doc = new SvgDocument();
doc.Load("sample.svg");                     // <-- replace with your file

// 2. Get the root <svg> element
SVGSVGElement svgRoot = (SVGSVGElement)doc.RootElement;

// 3. Read the current viewBox
SVGAnimatedRect viewBox = svgRoot.ViewBox;

// The animated rect exposes the base (static) rectangle.
// Its members are X, Y, Width and Height (all doubles).
Console.WriteLine($"Current viewBox: " +
                  $"minX={viewBox.BaseVal.X}, " +
                  $"minY={viewBox.BaseVal.Y}, " +
                  $"width={viewBox.BaseVal.Width}, " +
                  $"height={viewBox.BaseVal.Height}");

// 4. (Optional) Create a new SVG with a different viewBox using the builder
var newDoc = new SvgDocument();
var builder = newDoc.RootElementBuilder()
                    .ViewBox(0, 0, 200, 100)   // sets the viewBox attribute
                    .Width(200)                // optional: set width attribute
                    .Height(100);              // optional: set height attribute

// 5. Save the new SVG
newDoc.Save("output.svg");
