using System;
using Aspose.Svg;
using Aspose.Svg.Filters;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document
        var doc = new SVGDocument();

        // 2. Build a filter definition
        var filter = new SVGFilterElementBuilder()
                         .Id("imgFilter")
                         .X("0")
                         .Y("0")
                         .Width("200")
                         .Height("200")
                         // 3. Add an <feImage> primitive and set its href
                         .AddFeImage()
                             .Href("https://example.com/logo.png")   // <-- the call we are interested in
                             .Result("imgResult")
                         .Parent()                                   // go back to the filter builder
                     .Build();

        // 4. Append the filter to the <defs> section
        doc.RootElement.AppendChild(filter);

        // 5. Create a rectangle that uses the filter
        var rect = new SVGRectElementBuilder()
                       .X("0")
                       .Y("0")
                       .Width("200")
                       .Height("200")
                       .Fill("url(#imgResult)")   // use the image produced by <feImage>
                       .Filter("url(#imgFilter)")
                       .Build();

        doc.RootElement.AppendChild(rect);

        // 6. Save the SVG
        doc.Save("feImage_example.svg");
    }
}
