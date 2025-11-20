using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Create a <filter> element that will hold the lighting primitive
        var filter = (SVGFilterElement)doc.CreateElement("filter");
        filter.SetAttribute("id", "diffuseLighting");
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feDiffuseLighting> element
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
                                 .DiffuseConstant(1.5)   // <-- sets the diffuseConstant attribute
                                 .SurfaceScale(2.0);     // optional, just to show another builder call

        // Build the concrete element and add it to the filter
        SVGFEDiffuseLightingElement feDiffuse = diffuseBuilder.BuildElement(doc);
        filter.AppendChild(feDiffuse);

        // 4. Add a simple light source (a distant light) – required for the effect
        var distantLight = new SVGFEDistantLightElementBuilder()
                               .Azimuth(45)          // direction of the light
                               .Elevation(45)        // height of the light
                               .BuildElement(doc);
        feDiffuse.AppendChild(distantLight);

        // 5. Create a shape that uses the filter
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.SetAttribute("x", "20");
        rect.SetAttribute("y", "20");
        rect.SetAttribute("width", "160");
        rect.SetAttribute("height", "120");
        rect.SetAttribute("fill", "orange");
        rect.SetAttribute("filter", "url(#diffuseLighting)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("DiffuseLightingExample.svg");
    }
}
