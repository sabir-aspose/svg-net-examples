using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <style> element with a CSS rule.
        var styleBuilder = new SVGStyleElementBuilder()
            .Type("text/css")                 // optional: set MIME type
            .Media("screen")                  // optional: set media attribute
            .AddRule("rect", b =>               // selector + RuleBuilder
            {
                b.AddProperty("fill", "steelblue");
                b.AddProperty("stroke", "black");
                b.AddProperty("stroke-width", "2");
            });

        // 3. Add the style element to the document.
        SVGStyleElement styleElem = styleBuilder.Build(doc);

        // 4. Add a simple rectangle so the style can be seen.
        var rect = doc.RootElement.AppendChild(
            new SVGRectElement(doc)
            {
                X = 10, Y = 10, Width = 100, Height = 60
            });

        // 5. Save the SVG.
        doc.Save("styled.svg");
    }
}
