using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGTransform, SVGTransformList, etc.

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVGTransform instance
        SVGTransform transform = new SVGTransform();

        // 2. Define a translation (tx = 30, ty = 50)
        transform.SetTranslate(30f, 50f);

        // 3. Read the transformation type
        ushort type = transform.Type;   // <-- this is the property we are interested in

        // 4. The constant values are defined on the interface; for illustration we just print the numeric value
        Console.WriteLine($"Transform type code: {type}");

        // 5. (Optional) Add the transform to a list – useful when working with an element’s “transform” attribute
        SVGTransformList list = new SVGTransformList();
        list.AppendItem(transform);

        // 6. Show the string representation of the whole list
        Console.WriteLine($"Transform list: {list}");
    }
}
