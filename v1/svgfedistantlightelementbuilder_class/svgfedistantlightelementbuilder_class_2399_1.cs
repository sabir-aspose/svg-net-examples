using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a filter that uses a distant light source.
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("myFilter")
            .Width(200).Height(200);

        // 3. Build the <feDistantLight> element.
        var distantLight = new SVGFEDistantLightElementBuilder()
            .Azimuth(45)                // light coming from 45°
            .Elevation(30)              // 30° above the plane
            .Attribute("custom", "value")   // optional extra attribute
            .Build(doc);                // creates the actual element

        // 4. Use the light inside a lighting primitive (e.g., feDiffuseLighting).
        var diffuseLighting = new SVGFECompositeElementBuilder()
            .Operator(CompositeOperator.Over)   // just an example primitive
            .AddChild(distantLight);             // attach the light source

        // 5. Assemble the filter.
        filterBuilder.AddChild(diffuseLighting);
        doc.RootElement.AppendChild(filterBuilder.Build(doc));

        // 6. Save the SVG (optional – shows that the document is valid).
        doc.Save("distant-light.svg");
    }
}
