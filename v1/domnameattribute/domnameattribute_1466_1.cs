using System;
using System.Reflection;
using Aspose.Svg;
using Aspose.Svg.Dom.Attributes;   // contains DOMNameAttribute

// 1️⃣ Declare a class that represents a custom DOM element
[DOMName("my-custom-element")]          // <-- the official DOM name
public sealed class MyCustomElement
{
    // class implementation can be empty for this demo
}

class Program
{
    static void Main()
    {
        // 2️⃣ Obtain the DOMNameAttribute applied to MyCustomElement
        var attr = typeof(MyCustomElement)
            .GetCustomAttribute<DOMNameAttribute>(inherit: false);

        if (attr != null)
        {
            Console.WriteLine($"DOM name for {nameof(MyCustomElement)} = \"{attr.Name}\"");
        }
        else
        {
            Console.WriteLine("DOMNameAttribute not found.");
        }
    }
}
