using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

// 1. Load an existing SVG that contains a <radialGradient id="myGrad">
SvgDocument doc = new SvgDocument("input.svg");

// 2. Retrieve the radial‑gradient element by its id
SVGRadialGradientElement radial = doc.GetElementById("myGrad") as SVGRadialGradientElement;
if (radial == null)
{
    Console.WriteLine("Radial gradient not found.");
    return;
}

// 3. Read the current 'cy' value (the centre‑Y coordinate)
SVGAnimatedLength cyLength = radial.Cy;               // property from the context
Console.WriteLine($"Original cy = {cyLength.BaseVal.Value}{cyLength.BaseVal.UnitType}");

// ---------------------------------------------------------------
// 4. Create a new radial gradient from scratch using the builder
SVGRadialGradientElementBuilder builder = new SVGRadialGradientElementBuilder();

//    Set centre X, centre Y (cy) and radius
builder.Cx(50, LengthType.Px)          // sets the 'cx' attribute
       .Cy(30, LengthType.Px)          // <-- sets the 'cy' attribute
       .R (40, LengthType.Px);         // sets the 'r' attribute

// 5. Build the element and add it to the document
SVGRadialGradientElement newRadial = builder.Build();   // Build() is the standard way to obtain the element
doc.RootElement.AppendChild(newRadial);

// 6. Verify that the builder‑set value is reflected in the element
Console.WriteLine($"New gradient cy = {newRadial.Cy.BaseVal.Value}{newRadial.Cy.BaseVal.UnitType}");

// 7. (Optional) Save the modified SVG
doc.Save("output.svg");
