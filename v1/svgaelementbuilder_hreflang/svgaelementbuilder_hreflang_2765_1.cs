using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new Document();

        // 2. Build an <a> element:
        //    - href   : URL of the linked resource
        //    - hreflang: language of that resource (English)
        //    - content: a simple text node inside the link
        var aBuilder = new SVGAElementBuilder()
                           .Href("https://example.com")
                           .HrefLang("en");   // <-- sets hreflang attribute

        // 3. Add a text element as the child of the <a> element
        var textBuilder = new SVGTextElementBuilder()
                              .Text("Visit Example.com");

        // 4. Compose the final element hierarchy
        aBuilder.AddChild(textBuilder);   // ICompositeElementBuilder support

        // 5. Insert the built <a> element into the root <svg>
        doc.Root.AppendChild(aBuilder.Build(doc));

        // 6. Save the SVG (optional – just to see the result)
        doc.Save("output.svg");
        Console.WriteLine("SVG with <a hreflang=\"en\"> created.");
    }
}
