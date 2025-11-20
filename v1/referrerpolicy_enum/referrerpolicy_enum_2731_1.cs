using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document
        var doc = new SVGDocument();

        // 2. Build an <a> element with a referrer‑policy attribute
        var aBuilder = new SVGAElementBuilder()
            .Href("https://example.com")                     // target URL
            .Target(Target.Blank)                            // open in new tab/window
            .ReferrerPolicy(ReferrerPolicy.StrictOriginWhenCrossOrigin); // ← key line

        // 3. Inside the link, draw a red rectangle (using the generic ElementBuilder)
        var rectBuilder = new SVGRectElementBuilder()
            .X(10).Y(10)
            .Width(180).Height(80)
            .Fill("red");

        // 4. Append the rectangle to the <a> element
        aBuilder.AppendChild(rectBuilder);

        // 5. Append the completed <a> element to the document root
        doc.RootElement.AppendChild(aBuilder);

        // 6. Save the SVG file
        doc.Save("referrer_policy_example.svg");
    }
}
