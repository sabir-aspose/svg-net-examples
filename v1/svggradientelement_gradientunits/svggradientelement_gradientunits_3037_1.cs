using Aspose.Svg;                 // core SVG classes
using Aspose.Svg.Builder;         // builder extensions

// 1. Create an empty SVG document
var doc = new SVGDocument();

// 2. Add a radial gradient and set its coordinate system
//    (here we use UserSpaceOnUse – the gradient uses absolute SVG units)
doc.Root.AddRadialGradient("myGrad", builder =>
{
    builder.Cx(50)                // centre X
           .Cy(50)                // centre Y
           .R(40)                 // radius
           .GradientUnits(CoordinateUnits.UserSpaceOnUse);
});

// 3. Create a rectangle that will be filled with the gradient
var rect = doc.CreateElement("rect");
rect.SetAttribute("x",      "0");
rect.SetAttribute("y",      "0");
rect.SetAttribute("width",  "200");
rect.SetAttribute("height", "200");
rect.SetAttribute("fill",   "url(#myGrad)");

// 4. Insert the rectangle into the SVG tree
doc.Root.AppendChild(rect);

// 5. Save the result
doc.Save("gradient.svg");
