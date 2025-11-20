using System;
using Aspose.Svg;
using Aspose.Svg.Dom;
using Aspose.Svg.Collections;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("input.svg");

        // Find an element (e.g., a <rect> with id="myRect")
        var rect = doc.GetElementById("myRect") as Element;
        if (rect == null) return;

        // The live token list that backs the element's "class" attribute
        DOMTokenList classList = rect.ClassList;

        // Add new class names – duplicates are ignored automatically
        classList.Add("highlight", "selected");

        // Optional: verify the addition
        Console.WriteLine($"Classes now: {classList.Value}");   // e.g. "oldClass highlight selected"
        Console.WriteLine($"Count: {classList.Length}");

        // Save the modified SVG
        doc.Save("output.svg");
    }
}
