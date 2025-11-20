using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        using var doc = new Document();

        // 2. Create a <filter> element that will hold the lighting primitive
        var filterBuilder = new SVGFilterElementBuilder()
                                .Attribute("id", "myFilter");

        // 3. Build a <feDiffuseLighting> element using the concrete builder
        var diffuseBuilder = new SVGFEDiffuseLightingElementBuilder()
                                 .DiffuseConstant(1.2)               // specific to this builder
                                 .Attribute("lighting-color", "#fff")
                                 .AddScript(script =>                     // method inherited from the base class
                                 {
                                     script.Type("application/ecmascript")
                                           .Content("console.log('lighting applied');");
                                 });

        // 4. Build the element and add it to the filter
        SVGFEDiffuseLightingElement diffuse = diffuseBuilder.Build(doc);
        filterBuilder.AddChild(diffuse);

        // 5. Append the filter to the SVG root
        doc.RootElement.AppendChild(filterBuilder.Build(doc));

        // 6. (Optional) Use the filter on a simple rectangle
        var rectBuilder = new SVGRectElementBuilder()
                              .X(10).Y(10).Width(200).Height(100)
                              .Style("fill:orange;filter:url(#myFilter)");
        doc.RootElement.AppendChild(rectBuilder.Build(doc));

        // 7. Save the SVG
        doc.Save("lighting.svg");
    }
}
