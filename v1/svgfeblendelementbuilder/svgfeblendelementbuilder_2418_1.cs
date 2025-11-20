using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build a <filter> element that will contain the <feBlend>
        var filterBuilder = new SVGFilterElementBuilder()
            .Id("blendFilter")
            .X(0).Y(0).Width("200%").Height("200%");

        // 3. Build the <feBlend> element
        var blendBuilder = new SVGFEBlendElementBuilder()
            // set the first input (default is "SourceGraphic")
            .Attribute("in", "SourceGraphic")
            // set the second input – here we blend with the alpha channel
            .In2(FilterInput.SourceAlpha)               // confirmed method
            // choose a blend mode
            .Attribute("mode", "multiply");

        // 4. Add the built <feBlend> to the filter
        filterBuilder.AddChild(blendBuilder.BuildElement(doc));

        // 5. Append the filter to the <defs> section of the document
        doc.RootElement.AppendChild(filterBuilder.BuildElement(doc));

        // 6. Create a rectangle that uses the filter
        var rect = new SVGRectElementBuilder()
            .X(10).Y(10).Width(180).Height(180)
            .Fill("orange")
            .Attribute("filter", "url(#blendFilter)")
            .BuildElement(doc);
        doc.RootElement.AppendChild(rect);

        // 7. Save the SVG
        doc.Save("BlendExample.svg");
        Console.WriteLine("SVG with <feBlend> saved as BlendExample.svg");
    }
}
