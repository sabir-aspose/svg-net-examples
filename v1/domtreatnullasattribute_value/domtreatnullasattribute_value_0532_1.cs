using System;
using System.Reflection;
using Aspose.Svg.Dom.Attributes;   // <-- attribute lives here

// 1. A class whose property is annotated with the attribute
public class MyShape
{
    // When FillColor is null, the SVG engine will treat it as "#FF0000"
    [DOMTreatNullAsAttribute(typeof(string), "#FF0000")]
    public string FillColor { get; set; }
}

class Program
{
    static void Main()
    {
        // 2. Create an instance with a null value
        var shape = new MyShape { FillColor = null };

        // 3. Obtain the attribute applied to the FillColor property
        PropertyInfo prop = typeof(MyShape).GetProperty(nameof(MyShape.FillColor));
        var attr = (DOMTreatNullAsAttribute)prop
                     .GetCustomAttribute(typeof(DOMTreatNullAsAttribute));

        // 4. Read the fallback value from the attribute
        Console.WriteLine($"Member: {prop.Name}");
        Console.WriteLine($"Actual value: {shape.FillColor ?? "(null)"}");
        Console.WriteLine($"Treat‑null‑as value: {attr.Value}");
    }
}
