using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG document
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (or any element you need)
        Element rect = (Element)doc.GetElementsByTagName("rect")[0];

        // 1️⃣ Read the current class attribute
        Console.WriteLine("Original class: " + rect.ClassName);

        // 2️⃣ Replace it with a new class value
        rect.ClassName = "highlight selected";

        // Verify the change
        Console.WriteLine("Updated class: " + rect.ClassName);

        // 3️⃣ Find all elements that now have the "highlight" class
        HTMLCollection highlighted = doc.GetElementsByClassName("highlight");
        Console.WriteLine($"Elements with 'highlight' class: {highlighted.Length}");

        // (Optional) Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
