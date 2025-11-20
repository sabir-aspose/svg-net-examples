using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a new empty SVG document.
        var doc = new SVGDocument();

        // 2. Build a <style> element, set its type to CSS and add a simple rule.
        var styleBuilder = new SVGStyleElementBuilder()
                               .Type("text/css")               // <-- set the ‘type’ attribute
                               .AddRule("rect", r => r
                                   .AddProperty("fill", "steelblue"));

        // 3. Build the element and attach it to the root <svg>.
        SVGStyleElement styleElem = styleBuilder.Build();
        doc.RootElement.AppendChild(styleElem);

        // 4. Verify the value via the property.
        Console.WriteLine($"Style element type: {styleElem.Type}");

        // 5. Save the SVG (optional – just to see the result).
        doc.Save("output.svg");
    }
}
