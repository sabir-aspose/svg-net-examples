using System;
using System.Reflection;
using Aspose.Svg.Dom.Attributes;   // <-- attribute lives here

// Apply the attribute to a class (or any member) that may contain null values.
[DOMTreatNullAsAttribute(typeof(string), "N/A")]
public class MySvgElement
{
    public string Title { get; set; }   // may be null
}

class Program
{
    static void Main()
    {
        // Get the attribute that we placed on MySvgElement
        var attr = typeof(MySvgElement)
            .GetCustomAttribute<DOMTreatNullAsAttribute>();

        if (attr != null)
        {
            // The Type property tells us which type the null‑value will be treated as.
            Console.WriteLine($"Null will be treated as type: {attr.Type.FullName}");
            Console.WriteLine($"Fallback value supplied: {attr.Value}");
        }
        else
        {
            Console.WriteLine("Attribute not found.");
        }
    }
}
