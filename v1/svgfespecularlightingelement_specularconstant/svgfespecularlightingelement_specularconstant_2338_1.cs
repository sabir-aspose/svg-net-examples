using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter that contains a feSpecularLighting primitive
        var filter = new SVGFilterElementBuilder()
                        .Id("specularFilter")
                        .Build(doc);

        var specular = new SVGFESpecularLightingElementBuilder()
                        .Result("specOut")          // name of the output image
                        .SpecularConstant(0.9)      // ← set the specular constant
                        .SpecularExponent(30)       // focus of the highlight
                        .SurfaceScale(1)            // height of the surface
                        .Build(filter);             // attach to the filter

        // 3. Read back the value that was set
        double currentConstant = specular.SpecularConstant.BaseVal;
        System.Console.WriteLine($"SpecularConstant = {currentConstant}");

        // 4. Apply the filter to a simple rectangle (optional)
        var rect = new SVGRectElementBuilder()
                        .X(10).Y(10).Width(200).Height(100)
                        .Fill("orange")
                        .Filter("url(#specularFilter)")
                        .Build(doc);

        // 5. Save the SVG
        doc.Save("SpecularLighting.svg");
    }
}
