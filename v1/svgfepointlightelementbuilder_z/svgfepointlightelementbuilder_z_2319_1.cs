using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build an <fePointLight> element and set its z‑coordinate
        var pointLightBuilder = new SVGFEPointLightElementBuilder()
                                    .Z(30.0);               // ← set the z attribute

        // 3. Create the element inside the document
        SVGFEPointLightElement pointLight = pointLightBuilder.Build(doc);

        // 4. (Optional) Put the point‑light into a filter so it can be used
        var filterBuilder = new SVGFilterElementBuilder()
                                .Attribute("id", "myFilter")
                                .Attribute("x", "0")
                                .Attribute("y", "0")
                                .Attribute("width", "200%")
                                .Attribute("height", "200%");

        // Build the <filter> element
        SVGFilterElement filter = filterBuilder.Build(doc);

        // Append the <fePointLight> to the filter
        filter.AppendChild(pointLight);

        // 5. Add the filter to the document’s <defs> section
        doc.RootElement.AppendChild(filter);

        // 6. Save the SVG (for demonstration)
        doc.Save("pointLight.svg");
        Console.WriteLine("SVG with fePointLight (z=30) saved.");
    }
}
