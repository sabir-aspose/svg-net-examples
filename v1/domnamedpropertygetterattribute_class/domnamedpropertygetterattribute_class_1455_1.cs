using System;
using Aspose.Svg;
using Aspose.Svg.Dom.Attributes;   // <-- attribute lives here

// A simple DOM‑like class that will be exposed to the SVG/JS engine
public class MyDomObject
{
    // The method that will be called for any named‑property access
    // e.g. in script:  value = myObj["color"];
    [DOMNamedPropertyGetter]               // <-- mark it as a named‑property getter
    public string GetNamedProperty(string name)
    {
        // Very basic implementation – just return a fixed string for demo
        return name switch
        {
            "color" => "red",
            "size"  => "large",
            _       => $"unknown property '{name}'"
        };
    }
}

// ------------------------------------------------------------
// Demonstration – normally the Aspose.SVG engine would call
// GetNamedProperty automatically when a script accesses a
// named property. Here we invoke it manually to show the
// attribute in action.
class Program
{
    static void Main()
    {
        var obj = new MyDomObject();

        Console.WriteLine(obj.GetNamedProperty("color")); // → red
        Console.WriteLine(obj.GetNamedProperty("size"));  // → large
        Console.WriteLine(obj.GetNamedProperty("foo"));   // → unknown property 'foo'
    }
}
