using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a filter that contains an feMorphology element.
        var filter = new SVGFilterElementBuilder()
                         .Id("morphFilter")
                         .AddChild(
                             new SVGFEMorphologyElementBuilder()
                                 .Operator(SVGFEMorphologyOperator.Erode)   // choose dilate/erode
                                 .Radius(5, 3)                               // rx = 5, ry = 3
                                 .Result("morphed"))
                         .Build();

        // 3. Append the filter to the <defs> section of the SVG.
        doc.RootElement.AppendChild(filter);

        // 4. Retrieve the created feMorphology element.
        var morphology = (SVGFEMorphologyElement)filter.FirstChild;

        // 5. Read the Y‑radius via the RadiusY property.
        double radiusY = morphology.RadiusY.BaseVal;   // SVGAnimatedNumber → BaseVal holds the numeric value

        System.Console.WriteLine($"feMorphology Y‑radius = {radiusY}");
    }
}
