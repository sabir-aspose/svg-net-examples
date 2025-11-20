using Aspose.Svg;
using Aspose.Svg.Builder;          // builder classes
using Aspose.Svg.Filters;          // filter‑related element types

// 1. Create an empty SVG document
Document doc = new Document();

// 2. Build a <feDiffuseLighting> element and configure a spot‑light source
var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
    .DiffuseConstant(1.0)                     // <feDiffuseLighting diffuseConstant="1">
    .WithFeSpotLight(spot =>                  // <feSpotLight …>
    {
        // Only the SpecularExponent method is documented in the reference,
        // but any other spot‑light attributes (X, Y, Z, PointsAtX, …) can be set
        // in the same way if needed.
        spot.SpecularExponent(30);           // <feSpotLight specularExponent="30">
    });

// 3. Build the concrete element and attach it to a <filter>
SVGFEDiffuseLightingElement feDiffuse = diffuseBuilder.BuildElement(doc);

var filter = doc.CreateElement("filter") as SVGFilterElement;
filter.SetAttribute("id", "myFilter");
filter.AppendChild(feDiffuse);

// 4. Add the filter to the SVG root (or to any element that will use it)
doc.RootElement.AppendChild(filter);

// 5. Save the SVG
doc.Save("result.svg");
