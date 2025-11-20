using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SvgDocument();

        // 2. Add a <filter> element that will hold the lighting primitive
        var filter = doc.CreateElement<SvgFilterElement>();
        doc.Root.AppendChild(filter);

        // 3. Build a specular‑lighting filter primitive
        var specularBuilder = new SVGFESpecularLightingElementBuilder();

        // (optional) set any supported attributes – the context only shows the
        // constructor, so we keep the element with default values.
        // e.g. specularBuilder.KernelUnitLength = new SvgLength(1);   // if such a property existed

        // 4. Create the actual <feSpecularLighting> element
        SvgFEBaseLightingElement specular = specularBuilder.Build();   // returns the built element

        // 5. Attach the lighting primitive to the filter
        filter.AppendChild(specular);

        // 6. Save the SVG (you will see an empty filter with a default lighting element)
        doc.Save("output.svg");
    }
}
