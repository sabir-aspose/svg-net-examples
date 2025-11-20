using System;
using Aspose.Svg;
using Aspose.Svg.Builder;          // contains SVGAElementBuilder and ReferrerPolicy

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build an <a> element that links to https://example.com
        // and uses the "origin" referrer policy (only the origin is sent)
        var aBuilder = new SVGAElementBuilder()
            .Href("https://example.com")
            .Rel("noopener")
            .ReferrerPolicy(ReferrerPolicy.Origin);   // <-- set the attribute

        // Append the built <a> element (with a simple text child) to the root
        var aElement = aBuilder.Build();
        aElement.AppendChild(doc.CreateTextNode("Visit Example"));
        doc.RootElement.AppendChild(aElement);

        // Save the SVG to a file (or stream)
        doc.Save("output.svg");
        Console.WriteLine("SVG with referrerPolicy created.");
    }
}
