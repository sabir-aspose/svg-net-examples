using System;
using Aspose.Svg;

class Program
{
    static void Main()
    {
        // Load an SVG file (replace with your own path)
        var doc = new Document("sample.svg");

        // Get all <rect> elements in the document
        HTMLCollection rects = doc.GetElementsByTagName("rect");

        // Show how many rectangles were found
        Console.WriteLine($"Found {rects.Length} <rect> element(s).");

        // Iterate through the collection and print the value of the "id" attribute
        for (int i = 0; i < rects.Length; i++)
        {
            var element = (Element)rects.Item(i);
            // The GetAttribute method is part of the Element API (standard DOM)
            string id = element.GetAttribute("id");
            Console.WriteLine($"Rect #{i + 1} – id: {id}");
        }
    }
}
