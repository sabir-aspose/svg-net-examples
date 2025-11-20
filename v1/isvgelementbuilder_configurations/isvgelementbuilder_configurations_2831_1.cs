using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document – it provides the context for the element.
        using var document = new Document();

        // 2. Create a generic element builder (here we build a <rect> element).
        //    SVGElementBuilder<T> is the concrete implementation of ISVGElementBuilder.
        var rectBuilder = new SVGElementBuilder<SVGRectElement>();

        // 3. Add a custom configuration action.
        //    The action receives the SVGElement that will be built and can modify it.
        rectBuilder.Configurations.Add(elem =>
        {
            // Cast to the concrete type to access element‑specific members if needed.
            var rect = (SVGRectElement)elem;
            rect.SetAttribute("x", "10");
            rect.SetAttribute("y", "20");
            rect.SetAttribute("width", "100");
            rect.SetAttribute("height", "50");
            rect.SetAttribute("fill", "orange");
        });

        // 4. Build the element and automatically attach it to the document.
        SVGRectElement rect = (SVGRectElement)rectBuilder.BuildElement(document);

        // 5. (Optional) Save the document to see the result.
        document.Save("output.svg");
    }
}
