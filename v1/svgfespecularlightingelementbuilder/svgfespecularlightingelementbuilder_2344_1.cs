using Aspose.Svg;                     // Core Aspose.SVG namespace
using Aspose.Svg.Dom;                 // For Document and element handling

class SpecularLightingDemo
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build the <feSpecularLighting> element.
        var specularBuilder = new SVGFESpecularLightingElementBuilder()
                                  .SpecularConstant(1.2)   // moderate specular strength
                                  .SpecularExponent(30)    // fairly tight highlight
                                  .SurfaceScale(3.0);      // surface height

        // 3. Create the element inside the document.
        SVGFESpecularLightingElement specularElem = specularBuilder.BuildElement(doc);

        // 4. (Optional) Add a child light source – a <fePointLight> for the demo.
        var pointLight = new SVGFEPointLightElementBuilder()
                            .X(0).Y(0).Z(200)          // position of the light
                            .BuildElement(doc);
        specularElem.AppendChild(pointLight);

        // 5. Insert the element into a <filter> definition.
        var filter = new SVGFilterElementBuilder()
                         .Id("mySpecularFilter")
                         .AppendChild(specularElem) // add the specular primitive
                         .BuildElement(doc);
        doc.RootElement.AppendChild(filter);

        // 6. Apply the filter to a simple rectangle (illustrative).
        var rect = new SVGRectElementBuilder()
                       .X(10).Y(10).Width(200).Height(100)
                       .Fill("orange")
                       .Filter("url(#mySpecularFilter)")
                       .BuildElement(doc);
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG.
        doc.Save("SpecularLighting.svg");
    }
}
