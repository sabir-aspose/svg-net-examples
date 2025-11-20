using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        Document doc = new Document();

        // 2‑3. Build an <fePointLight> element and set its position
        SVGFEPointLightElement pointLight = new SVGFEPointLightElementBuilder()
            .Attribute("x", "30")   // X‑coordinate of the light source
            .Attribute("y", "40")   // Y‑coordinate of the light source
            .Build(doc);            // Attach it to the document

        // 4. (Optional) add the element to a filter – omitted for brevity

        // 5. Read the animated values
        double xPos = pointLight.X.BaseVal;   // SVGAnimatedNumber → BaseVal holds the current value
        double yPos = pointLight.Y.BaseVal;

        System.Console.WriteLine($"Point light position: ({xPos}, {yPos})");
    }
}
