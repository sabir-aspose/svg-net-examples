using System;
using System.Reflection;
using Aspose.Svg;                     // brings Aspose.Svg.Dom.Attributes into scope
using Aspose.Svg.Dom.Attributes;    // where DOMNullableAttribute lives

// 1️⃣  A simple class that mimics an SVG element.
//     In real code you would inherit from a concrete Aspose.SVG DOM type
//     (e.g., Aspose.Svg.Dom.SvgElement) – the attribute works the same way.
public class MySvgElement
{
    // 2️⃣  The property may be cleared (set to null) because of the attribute.
    [DOMNullable]                     // <-- tells Aspose.SVG that null is allowed
    public string Title { get; set; }
}

class Program
{
    static void Main()
    {
        var elem = new MySvgElement();

        // Assign a non‑null value – normal usage.
        elem.Title = "Hello SVG";
        Console.WriteLine($"Title = \"{elem.Title}\"");

        // 3️⃣  Because the property is marked DOMNullable we can assign null.
        elem.Title = null;
        Console.WriteLine($"Title after clearing = {(elem.Title == null ? "null" : elem.Title)}");

        // 4️⃣  Verify that the attribute is present via reflection (optional).
        var propInfo = typeof(MySvgElement).GetProperty(nameof(MySvgElement.Title));
        bool hasNullable = propInfo.IsDefined(typeof(DOMNullableAttribute), inherit: false);
        Console.WriteLine($"DOMNullableAttribute applied? {hasNullable}");
    }
}
