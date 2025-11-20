using System;
using Aspose.Svg;                     // Document, SVG namespaces
using Aspose.Svg.Builder;             // Builder classes

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <feImage> filter primitive.
        var feImageBuilder = new SVGFEImageElementBuilder()
                                 .Attribute("href", "https://example.com/logo.png")
                                 .Attribute("x", "0")
                                 .Attribute("y", "0")
                                 .Attribute("width", "200")
                                 .Attribute("height", "200");

        // 3. Materialise the element (the Build method comes from SVGElementBuilder<T>).
        var feImageElement = feImageBuilder.Build(doc);

        // 4. (Optional) Show that the element was created.
        Console.WriteLine("Created element: " + feImageElement.Name);
        // Output: Created element: feImage

        // 5. Save the document – the <feImage> element is not automatically added to the
        //    document tree, so you would normally attach it to a <filter> element here.
        //    For this minimal demo we just save the empty SVG.
        doc.Save("empty.svg");
    }
}
