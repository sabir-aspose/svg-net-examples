using System;
using Aspose.Svg.Dom.Attributes;   // namespace that contains DOMNoInterfaceObjectAttribute

// 1️⃣  Apply the attribute to an interface that represents a custom SVG element.
[DOMNoInterfaceObject]                     // <- tells the ECMAScript binding “no JS object”
public interface IMyCustomShape
{
    // C#‑only members – they will never appear in a script environment.
    void Render();
}

// 2️⃣  A concrete class that implements the interface.
public class MyCustomShape : IMyCustomShape
{
    public void Render()
    {
        Console.WriteLine("Rendering MyCustomShape");
    }
}

// 3️⃣  Demonstrate that the attribute is present at runtime.
class Program
{
    static void Main()
    {
        // Retrieve the attribute via reflection.
        var attr = (DOMNoInterfaceObjectAttribute)Attribute.GetCustomAttribute(
                        typeof(IMyCustomShape),
                        typeof(DOMNoInterfaceObjectAttribute));

        Console.WriteLine(attr != null
            ? "DOMNoInterfaceObjectAttribute is applied."
            : "Attribute not found.");

        // Use the class normally from C#.
        IMyCustomShape shape = new MyCustomShape();
        shape.Render();                     // → prints “Rendering MyCustomShape”
    }
}
