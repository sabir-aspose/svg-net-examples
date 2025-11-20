using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;          // SVGTransform, SVGTransformList

class Program
{
    static void Main()
    {
        // 1. Create an empty transform list
        SVGTransformList tList = new SVGTransformList();

        // 2. Create a translate transform (tx = 30, ty = 15)
        SVGTransform translate = new SVGTransform();
        translate.SetTranslate(30f, 15f);   // method confirmed in the docs

        // 3. Append the transform to the list
        tList.AppendItem(translate);

        // 4. Inspect the list
        Console.WriteLine($"Number of items: {tList.NumberOfItems}");
        Console.WriteLine($"First item type: {tList.GetItem(0).Type}");
        Console.WriteLine("List as string: " + tList.ToString());

        // 5. (optional) Replace the first item with a new one
        SVGTransform scale = new SVGTransform();
        scale.SetTranslate(0f, 0f); // just an example; you could use SetScale, SetMatrix, etc.
        tList.ReplaceItem(scale, 0);

        Console.WriteLine("After replacement: " + tList.ToString());
    }
}
