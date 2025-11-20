using System;
using System.Collections.Generic;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document that will host the element.
        var document = new Document();

        // 2. Use a concrete builder – here we build a <title> element.
        var titleBuilder = new SVGTitleElementBuilder();

        // 3. Add a standard attribute via the builder helper.
        titleBuilder.Attribute("id", "myTitle");

        // 4. Add a custom configuration manually.
        //    The delegate receives the built SVGElement and can modify it.
        titleBuilder.Configurations.Add(elem =>
        {
            // Cast to the concrete type if you need type‑specific members.
            var title = (SVGTitleElement)elem;
            title.TextContent = "Hello, Aspose.SVG!";
        });

        // 5. Build the element and attach it to the document.
        SVGTitleElement title = titleBuilder.Build(document);
        document.RootElement.AppendChild(title);

        // 6. (Optional) Save the SVG to verify the result.
        document.Save("output.svg");
    }
}
