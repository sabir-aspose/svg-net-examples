using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Dom.Css;

class PlayDuringDemo
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Find the element we want to affect – e.g., the first <text> node
        var textNode = doc.GetElementsByTagName("text")[0] as SVGElement;
        if (textNode == null) return;

        // The element’s style implements ICSS2Properties
        var cssProps = textNode.Style as ICSS2Properties;
        if (cssProps == null) return;

        // Set the play-during property (any valid CSS value)
        cssProps.PlayDuring = "auto";   // play the associated audio automatically

        // Optionally read it back
        Console.WriteLine($"PlayDuring = {cssProps.PlayDuring}");

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
