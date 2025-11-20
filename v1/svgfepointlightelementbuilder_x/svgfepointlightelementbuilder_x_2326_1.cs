using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <fePointLight> element and set its x‑coordinate
        //    (here we place the light source at x = 120)
        SVGFEPointLightElement pointLight = new SVGFEPointLightElementBuilder()
                                                .X(120)          // <-- sets the ‘x’ attribute
                                                .Build(doc);     // creates the element in the document

        // 3. (Optional) Add the point‑light to a filter so the document can use it
        var filter = new SVGFilterElementBuilder()
                        .Attribute("id", "myFilter")
                        .Build(doc);

        filter.AppendChild(pointLight);
        doc.RootElement.AppendChild(filter);

        // 4. Save the SVG (for demonstration)
        doc.Save("pointLightExample.svg");
    }
}
