using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;          // for the builder classes
using Aspose.Svg.Renderer;        // optional – only if you want to render

// 1. Create an empty SVG document
var doc = new SVGDocument();

// 2. Build a <radialGradient> element
var gradBuilder = new SVGRadialGradientElementBuilder(doc)
    .Id("myGrad")                     // give the gradient an id
    .Cx(50, LengthType.Px)            // centre X
    .Cy(50, LengthType.Px)            // centre Y
    .Fx(30, LengthType.Px)            // focal point X
    .Fy(30, LengthType.Px)            // focal point Y
    .R(40, LengthType.Px);            // radius (inherited from SVGGradientElement)

SVGRadialGradientElement radialGrad = gradBuilder.Build();

// 3. Add the gradient to the <defs> section of the SVG
var defs = doc.RootElement.AppendChild("defs");
defs.AppendChild(radialGrad);

// 4. Create a shape that uses the gradient
var circle = doc.RootElement.AppendChild("circle");
circle.SetAttribute("cx", "100");
circle.SetAttribute("cy", "100");
circle.SetAttribute("r",  "80");
circle.SetAttribute("fill", "url(#myGrad)");

// 5. (optional) Save the SVG file
doc.Save("radialGradient.svg");

// 6. Demonstrate reading back an attribute
double cxValue = radialGrad.Cx.BaseVal.Value;   // 50 (as set above)
System.Console.WriteLine($"Gradient centre X = {cxValue}");
