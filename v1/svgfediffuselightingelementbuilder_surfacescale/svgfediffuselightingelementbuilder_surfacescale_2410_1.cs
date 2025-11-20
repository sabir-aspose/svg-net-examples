using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Filters;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SvgDocument();

        // 2. Build an <feDiffuseLighting> element.
        var diffuseLighting = new SVGFEDiffuseLightingElementBuilder()
            .SurfaceScale(2.5)          // height of the surface for lighting
            .DiffuseConstant(1.0)       // optional – how much diffuse light is applied
            .Result("diffuseOut");      // name of the output of this primitive

        // 3. Create a filter and add the built primitive.
        var filter = new SvgFilterBuilder()
            .Id("myDiffuseFilter")
            .AddPrimitive(diffuseLighting)   // adds the <feDiffuseLighting> element
            .Build();                         // builds the <filter> element

        // 4. Append the filter to the SVG root.
        doc.RootElement.AppendChild(filter);

        // 5. Create a rectangle that uses the filter.
        var rect = new SvgRectElement(doc);
        rect.X = new SVGAnimatedLength(10);
        rect.Y = new SVGAnimatedLength(10);
        rect.Width = new SVGAnimatedLength(200);
        rect.Height = new SVGAnimatedLength(200);
        rect.Fill = new SVGAnimatedPaint("url(#myDiffuseFilter)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG.
        doc.Save("DiffuseLightingExample.svg");
    }
}
