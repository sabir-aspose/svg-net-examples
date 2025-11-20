using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        var doc = new SVGDocument();

        // Build an <a> element that links to an external image
        // The builder for <a> implements IXLinkAttributeSetter,
        // therefore we can set both xlink:href and xlink:title.
        doc.RootElement.AddChild<SVGAnchorElementBuilder>(a =>
        {
            a.XlinkHref("https://example.com/logo.svg")   // <a xlink:href="…">
             .XlinkTitle("Company logo");                // <a xlink:title="Company logo">
            
            // Inside the link we place a simple <image> element
            a.AddChild<SVGImageElementBuilder>(img =>
            {
                img.X("0")      // position
                   .Y("0")
                   .Width("200")
                   .Height("100")
                   .Href("https://example.com/logo.svg"); // <image href="…">
            });
        });

        // Save the SVG file
        doc.Save("linked-image.svg");
    }
}
