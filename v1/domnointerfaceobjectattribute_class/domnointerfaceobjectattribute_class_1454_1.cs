using System;
using System.Reflection;
using Aspose.Svg;
using Aspose.Svg.Dom.Attributes;

namespace SvgDemo
{
    // 1️⃣ Mark an interface with the attribute.
    [DOMNoInterfaceObject]
    public interface ICustomSvgElement
    {
        // Interface members that you might expose to a script engine.
        string Id { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // 2️⃣ Use reflection to verify that the attribute is present.
            Type iface = typeof(ICustomSvgElement);
            bool hasNoInterfaceObj = iface.IsDefined(typeof(DOMNoInterfaceObjectAttribute), inherit: false);

            Console.WriteLine($"ICustomSvgElement has [DOMNoInterfaceObject] ? {hasNoInterfaceObj}");

            // 3️⃣ (Optional) Retrieve the attribute instance and read its TypeId.
            var attr = iface.GetCustomAttribute<DOMNoInterfaceObjectAttribute>();
            if (attr != null)
            {
                Console.WriteLine($"Attribute TypeId: {attr.TypeId}");
            }
        }
    }
}
