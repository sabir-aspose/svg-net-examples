using System;
using Aspose.Svg;                     // Core SVG classes
using Aspose.Svg.Dom;                 // DOM nodes
using Aspose.Svg.Dom.Css;             // ICSS2Properties

class Program
{
    static void Main()
    {
        // Load an existing SVG (or create a new one)
        var doc = new SVGDocument("input.svg");

        // Find the first <text> element (any element that has a style)
        var textNode = doc.RootElement.GetElementsByTagName("text")[0] as SVGTextElement;
        if (textNode == null) return;

        // The Style property implements ICSS2Properties
        ICSS2Properties style = textNode.Style;

        // 1️⃣ Read the current weight
        Console.WriteLine("Current font-weight: " + style.FontWeight);

        // 2️⃣ Change the weight to bold
        style.FontWeight = "bold";

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
