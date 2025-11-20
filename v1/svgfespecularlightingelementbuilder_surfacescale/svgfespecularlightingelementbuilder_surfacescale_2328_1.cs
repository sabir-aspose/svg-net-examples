using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Create a <filter> element and attach it to the root.
        var filter = new SVGFilterElement(doc);
        doc.RootElement.AppendChild(filter);

        // 3. Build an <feSpecularLighting> element with a surfaceScale of 3.0.
        var specularLighting = new SVGFESpecularLightingElementBuilder()
                                   .SurfaceScale(3.0)          // height of the surface for lighting
                                   .SpecularConstant(1.0)      // optional – specular reflection constant
                                   .SpecularExponent(20.0)     // optional – focus of the highlight
                                   .Build();                   // creates the actual element

        // 4. Add the built element to the filter.
        filter.AppendChild(specularLighting);

        // (Optional) Save the SVG to see the result.
        doc.Save("specular-lighting.svg");
    }
}
