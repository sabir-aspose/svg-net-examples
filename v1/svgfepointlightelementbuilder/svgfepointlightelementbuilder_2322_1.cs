using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build an <fePointLight> element.
        var pointLight = new SVGFEPointLightElementBuilder()
            // set the required coordinates of the point light source
            .Attribute("x", "30")   // x‑coordinate
            .Attribute("y", "40")   // y‑coordinate
            .Attribute("z", "50")   // z‑coordinate
            // optional: add a small script that runs when the filter is applied
            .AddScript(scriptBuilder =>
            {
                scriptBuilder
                    .Attribute("type", "application/ecmascript")
                    .AddContent("console.log('fePointLight created');");
            })
            // materialise the element inside the document
            .Build(doc);

        // 3. (Optional) Append the element to a filter so the document is valid.
        var filter = new SVGFilterElementBuilder()
            .Attribute("id", "myFilter")
            .Build(doc);
        filter.AppendChild(pointLight);

        // 4. Save the SVG (for demonstration purposes).
        doc.Save("pointLight.svg");
    }
}
