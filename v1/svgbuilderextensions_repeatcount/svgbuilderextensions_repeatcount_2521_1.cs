using Aspose.Svg;
using Aspose.Svg.Builder;          // contains the extension methods

// 1. Create an empty SVG document.
SvgDocument doc = new SvgDocument();

// 2. Add a rectangle that will be animated.
var rectBuilder = doc.Root()
    .AddElement("rect")                     // returns a builder that implements ISVGElementBuilder
    .SetAttribute("x", "20")
    .SetAttribute("y", "20")
    .SetAttribute("width", "120")
    .SetAttribute("height", "80")
    .SetAttribute("fill", "steelblue");

// 3. Add an <animate> element to the rectangle and set repeatCount = 5.
rectBuilder
    .AddElement("animate")                  // builder for <animate>, implements IAnimationTimingAttributeSetter
    .SetAttribute("attributeName", "opacity")
    .SetAttribute("from", "1")
    .SetAttribute("to", "0")
    .SetAttribute("dur", "2s")
    .RepeatCount(5);                        // <-- here we use the extension

// 4. Save the SVG.
doc.Save("repeatCount_example.svg");
