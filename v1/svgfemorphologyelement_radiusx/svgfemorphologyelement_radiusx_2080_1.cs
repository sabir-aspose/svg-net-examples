using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SVGDocument();

        // 2. Add a <filter> element to the defs section.
        var filter = doc.RootElement.AppendChild<SVGFilterElement>("defs", "filter");
        filter.SetAttribute("id", "morph");

        // 3. Build an <feMorphology> primitive inside the filter.
        var morph = filter.AppendChild<SVGFEMorphologyElementBuilder>()
                         .Operator(MorphologyOperator.Dilate)   // operation type
                         .Radius(5.0, 3.0)                      // rx = 5, ry = 3
                         .Build();                             // returns SVGFEMorphologyElement

        // 4. Read the radius values via the properties.
        double rx = morph.RadiusX.BaseVal.Value;   // 5.0
        double ry = morph.RadiusY.BaseVal.Value;   // 3.0

        System.Console.WriteLine($"RadiusX = {rx}, RadiusY = {ry}");

        // (Optional) Save the SVG to verify the filter definition.
        doc.Save("morphology.svg");
    }
}
