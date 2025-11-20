using System;
using System.Reflection;
using Aspose.Svg;
using Aspose.Svg.Dom.Attributes;

// 1. Declare a custom SVG‑related class and annotate it with DOMNameAttribute
[DOMName("myCustomElement")]
public sealed class MyCustomElement
{
    // class implementation (empty for this demo)
}

// 2. Helper that reads the DOM name from the attribute
static string GetDomName<T>()
{
    // Get the attribute that was applied to the type T
    var attr = typeof(T).GetCustomAttribute<DOMNameAttribute>();
    return attr?.Name ?? "(no DOM name)";
}

// 3. Demo
class Program
{
    static void Main()
    {
        string domName = GetDomName<MyCustomElement>();
        Console.WriteLine($"DOM name for MyCustomElement = {domName}");
        // Output: DOM name for MyCustomElement = myCustomElement
    }
}
