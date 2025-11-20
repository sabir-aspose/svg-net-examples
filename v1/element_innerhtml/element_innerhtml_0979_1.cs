using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // Load an SVG file (any simple SVG will do)
        var doc = new Document("sample.svg");

        // Find the first <g> (group) element in the document
        var groups = doc.GetElementsByTagName("g");
        var group = groups.Length > 0 ? groups[0] as Element : null;
        if (group == null) return;

        // 1️⃣ Read the current inner markup
        Console.WriteLine("Original InnerHTML:");
        Console.WriteLine(group.InnerHTML);

        // 2️⃣ Replace the inner markup with a new <rect> element
        group.InnerHTML = "<rect x=\"10\" y=\"10\" width=\"80\" height=\"40\" fill=\"orange\"/>";

        // Verify the change
        Console.WriteLine("\nModified InnerHTML:");
        Console.WriteLine(group.InnerHTML);

        // Save the modified SVG
        doc.Save("sample_modified.svg");
    }
}
