using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Create an empty SVG document
        SVGDocument doc = new SVGDocument();

        // The root <svg> element
        Element root = doc.DocumentElement;

        // 1️⃣ A text node that contains only whitespace
        Text wsNode = new Text("\n    ");          // line‑break + spaces
        root.AppendChild(wsNode);

        // 2️⃣ A normal text node that will be rendered
        Text normalNode = new Text("Hello, Aspose!");
        root.AppendChild(normalNode);

        // Check the IsElementContentWhitespace flag
        Console.WriteLine($"wsNode.IsElementContentWhitespace   = {wsNode.IsElementContentWhitespace}");
        Console.WriteLine($"normalNode.IsElementContentWhitespace = {normalNode.IsElementContentWhitespace}");

        // Output:
        // wsNode.IsElementContentWhitespace   = True
        // normalNode.IsElementContentWhitespace = False
    }
}
