using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document.
        var doc = new Document();

        // 2. Build a <style> element that contains a CSS rule.
        var styleBuilder = new SVGStyleElementBuilder()
                               .Type("text/css")               // set the MIME type
                               .Content("rect { fill: red; }"); // CSS text

        // 3. Append the style element to the root <svg>.
        var styleElement = (SVGStyleElement)styleBuilder.Build(doc);
        doc.RootElement.AppendChild(styleElement);

        // 4. Obtain the associated style‑sheet via the Sheet property.
        IStyleSheet sheet = styleElement.Sheet;

        // 5. Read information from the style‑sheet.
        Console.WriteLine($"Style sheet MIME type: {sheet.Type}");

        // (Optional) Save the SVG to see the result.
        doc.Save("output.svg");
    }
}
