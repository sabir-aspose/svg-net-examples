using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new SVGDocument();

        // 2. Build the root <svg> element.
        var svgBuilder = new SVGSVGElementBuilder()
            .Width("200")
            .Height("200");

        // 3. Add a <style> element and set its type to CSS.
        svgBuilder.AddStyle(style =>
        {
            style.Type("text/css")                 // <-- sets the 'type' attribute
                 .AddRule("rect", rule =>          // a simple CSS rule
                 {
                     rule.AddProperty("fill", "steelblue");
                     rule.AddProperty("stroke", "black");
                 });
        });

        // 4. Add a rectangle so the style can be seen.
        svgBuilder.AddRect(rect =>
        {
            rect.X("20")
                .Y("20")
                .Width("160")
                .Height("160");
        });

        // 5. Attach the built <svg> element to the document and save.
        doc.RootElement = svgBuilder.Build();
        doc.Save("styled.svg");
    }
}
