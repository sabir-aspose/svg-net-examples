using System;
using Aspose.Svg;
using Aspose.Svg.Dom;

class ToggleAttributeDemo
{
    static void Main()
    {
        // Load a simple SVG document (could be any SVG file)
        var doc = new SVGDocument("sample.svg");

        // Get the first <rect> element (or any element you need)
        var rect = (SVGRectElement)doc.RootElement.GetElementsByTagName("rect")[0];

        // 1️⃣ Toggle the "visibility" attribute – add it if missing, remove it if present
        bool nowVisible = rect.ToggleAttribute("visibility");
        Console.WriteLine($"After first toggle, visibility present? {nowVisible}");

        // 2️⃣ Force the attribute to be present (adds it with empty value)
        rect.ToggleAttribute("visibility", true);
        Console.WriteLine($"Forced add – visibility present? {rect.HasAttribute("visibility")}");

        // 3️⃣ Force the attribute to be removed
        rect.ToggleAttribute("visibility", false);
        Console.WriteLine($"Forced remove – visibility present? {rect.HasAttribute("visibility")}");

        // Save the modified SVG (optional)
        doc.Save("sample_modified.svg");
    }
}
