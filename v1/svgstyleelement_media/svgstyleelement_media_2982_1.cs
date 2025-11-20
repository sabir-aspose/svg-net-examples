using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Svg;

class Program
{
    static void Main()
    {
        // 1. Create an empty SVG document (root <svg> is added automatically)
        var doc = new SVGDocument();

        // 2. Create a <style> element
        var style = (SVGStyleElement)doc.CreateElement("style");

        // 3. Set the media attribute – the style will be applied only when rendering for print
        style.Media = "print";

        // 4. (Optional) Set the type attribute – CSS is the default, but we can be explicit
        style.Type = "text/css";

        // 5. Add some CSS rules – these will be used only for the "print" medium
        style.TextContent = @"
            rect { fill: red; }
            .label { font-size: 14pt; }
        ";

        // 6. Append the style element to the root <svg>
        doc.RootElement.AppendChild(style);

        // 7. Add a sample rectangle so we can see the rule in action when printed
        var rect = (SVGRectElement)doc.CreateElement("rect");
        rect.X = new SVGLength(10);
        rect.Y = new SVGLength(10);
        rect.Width = new SVGLength(100);
        rect.Height = new SVGLength(50);
        doc.RootElement.AppendChild(rect);

        // 8. Save the SVG file
        doc.Save("styled_by_media.svg");
        Console.WriteLine("SVG saved – open it in a browser and use the print preview to see the style applied.");
    }
}
