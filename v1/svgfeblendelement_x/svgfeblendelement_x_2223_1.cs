using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains SVGFEBlendElementBuilder
using Aspose.Svg.Dom;              // for the SVG document model

class Program
{
    static void Main()
    {
        // 1. Load (or create) an SVG document
        var doc = new SVGDocument();

        // 2. Create a <filter> element that will hold the blend primitive
        var filter = doc.CreateElement("filter");
        filter.SetAttribute("id", "myBlend");
        doc.RootElement.AppendChild(filter);

        // 3. Build the <feBlend> element with the builder
        var blendBuilder = new SVGFEBlendElementBuilder()
            .SetAttribute("in", "SourceGraphic")   // first input
            .SetAttribute("in2", "BackgroundImage")// second input
            .SetAttribute("mode", "multiply");     // blend mode

        // 4. Append the built element to the filter
        var blendElement = blendBuilder.Build(doc);
        filter.AppendChild(blendElement);

        // 5. Apply the filter to a rectangle (just to show usage)
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "200");
        rect.SetAttribute("height", "100");
        rect.SetAttribute("fill", "red");
        rect.SetAttribute("filter", "url(#myBlend)");
        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("BlendExample.svg");
        Console.WriteLine("SVG with <feBlend> saved.");
    }
}
