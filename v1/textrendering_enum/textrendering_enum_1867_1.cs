using System;
using Aspose.Svg;
using Aspose.Svg.Builder;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a new SVG document.
        var doc = new SvgDocument();

        // 2. Add a <text> element.
        var text = doc.CreateElement("text");
        text.SetAttribute("x", "20");
        text.SetAttribute("y", "40");
        text.TextContent = "Aspose.SVG";

        // 3. Choose a rendering strategy.
        //    Here we use OptimizeLegibility – the enum value is converted to its name.
        TextRendering renderingMode = TextRendering.OptimizeLegibility;
        text.SetAttribute("text-rendering", renderingMode.ToString());

        // 4. Append the text node to the SVG root.
        doc.RootElement.AppendChild(text);

        // 5. Save the SVG file.
        doc.Save("TextRenderingExample.svg");
        Console.WriteLine("SVG saved with text‑rendering = " + renderingMode);
    }
}
