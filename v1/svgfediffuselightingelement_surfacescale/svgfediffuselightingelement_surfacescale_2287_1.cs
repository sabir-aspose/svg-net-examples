using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Define a filter that will contain the diffuse‑lighting primitive
        var filter = new SVGFilterElement(doc) { Id = "diffuseFilter" };
        doc.RootElement.AppendChild(filter);

        // 3. Build <feDiffuseLighting> and set surfaceScale = 2.5
        var diffuse = new SVGFEDiffuseLightingElementBuilder()
                          .SurfaceScale(2.5)          // height of the surface for lighting
                          .Build(doc);                // returns SVGFEDiffuseLightingElement

        // 4. Add a simple light source (distant light) – required child of feDiffuseLighting
        var light = new SVGFEDistantLightElementBuilder()
                        .Azimuth(45)               // direction of the light
                        .Elevation(55)             // height of the light
                        .Build(doc);
        diffuse.AppendChild(light);

        // 5. Insert the primitive into the filter
        filter.AppendChild(diffuse);

        // 6. Create a rectangle and apply the filter
        var rect = new SVGRectElement(doc)
        {
            X      = new SVGAnimatedLength(20),
            Y      = new SVGAnimatedLength(20),
            Width  = new SVGAnimatedLength(200),
            Height = new SVGAnimatedLength(100),
            Fill   = new SVGAnimatedPaint("orange"),
            Filter = new SVGAnimatedString("url(#diffuseFilter)")
        };
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("DiffuseLightingExample.svg");
    }
}
