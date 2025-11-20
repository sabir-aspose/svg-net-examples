using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Load an SVG document
        var doc = new Document("sample.svg");   // <-- any SVG file

        // 2. Get a specific element (e.g., the first <g> group)
        Element group = doc.QuerySelector("g");   // returns the first matching element

        if (group == null)
        {
            Console.WriteLine("No <g> element found.");
            return;
        }

        // 3. Find all <circle> elements that are descendants of that <g>
        NodeList circles = group.QuerySelectorAll("circle");

        // 4. Iterate the result and print each circle's "id" attribute (if present)
        foreach (Element circle in circles)
        {
            string id = circle.HasAttribute("id") ? circle.GetAttribute("id") : "(no id)";
            Console.WriteLine($"Circle found – id: {id}");
        }
    }
}
