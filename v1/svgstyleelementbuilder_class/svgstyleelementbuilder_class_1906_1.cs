using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new style‑element builder
        var styleBuilder = new SVGStyleElementBuilder()
            .Type("text/css")                     // set MIME type
            .Media("screen")                      // optional media query
            .AddComment("Main stylesheet");       // comment inside <style>

        // 2. Add a CSS rule with a RuleBuilder
        styleBuilder.AddRule(".myRect", rule =>
        {
            rule.Attribute("fill", "orange");
            rule.Attribute("stroke", "black");
            rule.Attribute("stroke-width", "2");
        });

        // 3. (optional) add a plain‑text rule
        styleBuilder.AddRule("@font-face", 
            "font-family: 'MyFont'; src: url('myfont.woff2');");

        // 4. Build the SVGStyleElement and attach it to a document
        SVGDocument doc = new SVGDocument();
        doc.RootElement.AppendChild(styleBuilder.Build());

        // 5. Save the SVG (for demonstration)
        doc.Save("styled.svg");
    }
}
