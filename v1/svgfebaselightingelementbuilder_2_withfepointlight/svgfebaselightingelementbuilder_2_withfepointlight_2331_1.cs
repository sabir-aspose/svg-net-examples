using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <feDiffuseLighting> element and attach a point light
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
            .DiffuseConstant(1.0)          // how strong the diffuse lighting is
            .SurfaceScale(2.0)             // height of the surface for the calculation
            .WithFePointLight(pl =>       // configure the point‑light source
            {
                // The SVGFEPointLightElementBuilder exposes the usual
                // attributes (X, Y, Z).  Set them here – the exact method
                // names are X(double), Y(double) and Z(double) in the
                // Aspose.SVG API.
                pl.X(0).Y(0).Z(0);        // light positioned at the origin
            });

        // 3. Create the actual <feDiffuseLighting> element inside the document
        SVGFEDiffuseLightingElement diffuseElement = diffuseBuilder.Build(doc);

        // 4. (Optional) Add the element to a filter definition
        var filterBuilder = new SVGFilterElementBuilder()
            .AddChild(diffuseElement)      // add the lighting primitive to the filter
            .Build(doc);                   // build the <filter> element

        // 5. Save the SVG (the filter can now be referenced from graphics)
        doc.Save("point‑light‑diffuse.svg");
    }
}
