using System;
using Aspose.Svg.Dom.Attributes;   // <-- where DOMObjectAttribute lives

// 1️⃣ Mark a custom class with the attribute
[DOMObject]                     // same as [DOMObjectAttribute] – the "Attribute" suffix is optional
public sealed class MySvgShape
{
    public string Name { get; set; } = "MyShape";
}

// 2️⃣ Simple code that checks whether the attribute is present
class Program
{
    static void Main()
    {
        var type = typeof(MySvgShape);

        // Retrieve the attribute (if any)
        var attr = Attribute.GetCustomAttribute(type, typeof(DOMObjectAttribute));

        Console.WriteLine(attr != null
            ? $"'{type.Name}' is marked with DOMObjectAttribute."
            : $"'{type.Name}' is NOT marked with DOMObjectAttribute.");
    }
}
