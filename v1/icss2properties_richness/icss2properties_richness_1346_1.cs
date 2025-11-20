using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Get the first <text> element – any element that supports CSS properties works
        var textNode = doc.RootElement.GetElementsByTagName("text")[0] as SVGElement;

        // The element implements ICSS2Properties, so we can set the Richness property
        var cssProps = (ICSS2Properties)textNode;
        cssProps.Richness = "0.8";               // value is a string, e.g. "0.8" (range 0‑1)

        // Optionally, verify the value
        Console.WriteLine($"Richness set to: {cssProps.Richness}");

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
