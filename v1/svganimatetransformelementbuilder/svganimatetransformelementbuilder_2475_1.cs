using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Create an empty SVG document
var doc = new SVGDocument();

// 2. Add a simple rectangle that will be animated
var rect = doc.CreateElement("rect");
rect.SetAttribute("x", "10");
rect.SetAttribute("y", "10");
rect.SetAttribute("width", "80");
rect.SetAttribute("height", "80");
rect.SetAttribute("fill", "orange");
doc.RootElement.AppendChild(rect);

// 3. Build an <animateTransform> element that rotates the rectangle
var animate = new SVGAnimateTransformElementBuilder()
                 .Type(TransformationType.Rotate)   // set type = "rotate"
                 .Build();                          // obtain the SVGAnimateTransformElement

// 4. Set the remaining required attributes (these are standard SVG attributes,
//    not part of the builder API shown in the docs)
animate.SetAttribute("attributeName", "transform");
animate.SetAttribute("from", "0 50 50");
animate.SetAttribute("to",   "360 50 50");
animate.SetAttribute("dur",  "5s");
animate.SetAttribute("repeatCount", "indefinite");

// 5. Attach the animation to the rectangle
rect.AppendChild(animate);

// 6. Save the SVG file
doc.Save("AnimatedRectangle.svg");
