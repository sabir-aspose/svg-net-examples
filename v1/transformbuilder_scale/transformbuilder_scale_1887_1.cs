using System;
using Aspose.Svg;
using Aspose.Svg.Builder;

class Program
{
    static void Main()
    {
        // Create a builder and add a non‑uniform scale (2× on X, 0.5× on Y)
        TransformBuilder builder = new TransformBuilder()
                                        .Scale(2.0, 0.5);

        // You can chain other transforms if needed, e.g. a translation:
        // .Translate(30, 40);

        // Get the SVG transform attribute string
        string transformAttr = builder.Build();

        // Use the string when creating an SVG element (example with a rectangle)
        SvgDocument doc = new SvgDocument();
        var rect = doc.CreateElement("rect");
        rect.SetAttribute("x", "10");
        rect.SetAttribute("y", "10");
        rect.SetAttribute("width", "100");
        rect.SetAttribute("height", "50");
        rect.SetAttribute("fill", "steelblue");
        rect.SetAttribute("transform", transformAttr);   // <-- apply the scale

        doc.RootElement.AppendChild(rect);
        doc.Save("scaled-rectangle.svg");
        Console.WriteLine($"Saved SVG with transform: {transformAttr}");
    }
}
