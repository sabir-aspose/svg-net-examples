using System;
using Aspose.Svg;                     // core Aspose.SVG namespace
using Aspose.Svg.Dom.Attributes;      // the attribute classes

// 1️⃣ Mark a class as a DOM object – the attribute is just metadata.
[DOMObject]
public class MyCustomSvgObject
{
    // No implementation needed for this demo.
}

class Program
{
    static void Main()
    {
        // 2️⃣ Create the attribute manually (uses the default constructor).
        var manualAttr = new DOMObjectAttribute();
        Console.WriteLine($"Created attribute instance: {manualAttr.GetType().Name}");

        // 3️⃣ Use reflection to check whether MyCustomSvgObject is marked with DOMObjectAttribute.
        bool hasDomObjectAttr = Attribute.IsDefined(
            typeof(MyCustomSvgObject), typeof(DOMObjectAttribute));

        Console.WriteLine($"MyCustomSvgObject has DOMObjectAttribute: {hasDomObjectAttr}");
    }
}
