using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // 1. Create a style element builder.
        var styleBuilder = new SVGStyleElementBuilder()
            // 2. Specify the stylesheet language (optional, defaults to "text/css").
            .Type("text/css")
            // 3. Set the media attribute – the CSS will be used only for screen output.
            .Media("screen")
            // 4. Add a simple CSS rule.
            .AddRule("rect", rule => rule.AddDeclaration("fill", "steelblue"));

        // 5. Build the SVGStyleElement instance.
        SVGStyleElement styleElement = styleBuilder.Build();

        // 6. Create a new SVG document and attach the style element.
        var document = new SVGDocument();
        document.RootElement.AppendChild(styleElement);

        // 7. Add a rectangle so we can see the style applied.
        var rect = new SVGRectElement(document);
        rect.X = new SVGLength(10);
        rect.Y = new SVGLength(10);
        rect.Width = new SVGLength(80);
        rect.Height = new SVGLength(80);
        document.RootElement.AppendChild(rect);

        // 8. Save the SVG (optional – just to verify the output).
        document.Save("styled.svg");
        Console.WriteLine("SVG with media‑specific style saved.");
    }
}
