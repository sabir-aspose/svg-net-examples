using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Load (or create) an SVG document.
var doc = new SVGDocument();

// 2. Create a simple graphic – a red circle that will be animated.
var circle = doc.CreateElement("circle") as SVGCircleElement;
circle.Cx.BaseVal = 50;          // centre X
circle.Cy.BaseVal = 50;          // centre Y
circle.R.BaseVal  = 20;          // radius
circle.Fill.BaseVal = "red";
doc.RootElement.AppendChild(circle);

// 3. Build the <animateMotion> element.
var animateMotion = new SVGAnimateMotionElementBuilder()
    // Define the motion path (a simple diagonal line).
    .Path(p => p.MoveTo(0, 0).LineTo(200, 200))
    // Animation duration – 4 seconds, repeat forever.
    .Dur("4s")
    .RepeatCount("indefinite")
    .Build();                     // returns SVGAnimateMotionElement

// 4. Attach the animation to the circle.
animateMotion.TargetElement = circle;

// 5. Add the animation element to the document (as a child of <svg>).
doc.RootElement.AppendChild(animateMotion);

// 6. Save the result.
doc.Save("animateMotion.svg");
