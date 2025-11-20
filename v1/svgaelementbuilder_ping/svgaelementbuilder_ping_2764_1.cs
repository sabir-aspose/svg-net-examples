using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Build an <a> element and set its href and ping attributes.
        var aBuilder = new SVGAElementBuilder()
                           .Href("https://example.com")                     // link target
                           .Ping("https://tracker1.com/ping https://tracker2.com/ping"); // ping URLs

        // 3. Add a simple graphic (a rectangle) inside the link.
        var rectBuilder = new SVGRectElementBuilder()
                              .X("10")
                              .Y("10")
                              .Width("80")
                              .Height("40")
                              .Fill("orange");

        // 4. Assemble the hierarchy: <a> → <rect>
        aBuilder.Add(rectBuilder);

        // 5. Append the built <a> element to the root <svg>.
        doc.RootElement.AppendChild(aBuilder.Build());

        // 6. Save the SVG file.
        doc.Save("PingLinkExample.svg");
        Console.WriteLine("SVG saved – check the 'ping' attribute on the <a> element.");
    }
}
