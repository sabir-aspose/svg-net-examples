using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;
using Aspose.Svg.Dom.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a new SVG document
        var doc = new SVGDocument();

        // Build an <a> element and set its href attribute
        var aBuilder = new SVGAElementBuilder(doc)
                           .Href("https://example.com");   // ← sets xlink:href

        // Add a simple text child so the link is visible
        aBuilder.AddChild(
            new SVGTextElementBuilder(doc)
                .Text("Visit Example")
                .Build());

        // Build the <a> element and insert it into the root
        SVGAElement aElement = aBuilder.Build();
        doc.RootElement.AppendChild(aElement);

        // ----- read the href back -----
        // The Href property returns an SVGAnimatedString.
        // Its BaseVal holds the actual string value.
        string linkedUrl = aElement.Href.BaseVal;
        Console.WriteLine($"The <a> element points to: {linkedUrl}");

        // (Optional) Save the SVG to a file
        doc.Save("link.svg");
    }
}
