using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;
using Aspose.Svg.Dom;

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVG document (only needed to obtain a factory object)
        var doc = new SVGDocument();

        // 2. Create two independent transforms
        SVGTransform translate = doc.RootElement.CreateSVGTransform();   // identity matrix
        translate.SetTranslate(30f, 50f);                               // → translate(30,50)

        SVGTransform scale = doc.RootElement.CreateSVGTransform();      // identity matrix
        scale.SetScale(2f, 2f);                                         // → scale(2,2)

        // 3. Build a transform list and add the transforms
        SVGTransformList list = new SVGTransformList();
        list.AppendItem(translate);
        list.InsertItemBefore(scale, 0);   // put scale before translate

        // 4. Inspect the list
        Console.WriteLine("Number of items : " + list.NumberOfItems);   // 2
        Console.WriteLine("First item type: " + list.GetItem(0).Type); // SVG_TRANSFORM_SCALE
        Console.WriteLine("List as string : " + list.ToString());

        // 5. Replace the second item with a fresh rotation transform
        SVGTransform rotate = doc.RootElement.CreateSVGTransform();
        rotate.SetRotate(45f, 0f, 0f);      // rotate(45)
        list.ReplaceItem(rotate, 1);

        Console.WriteLine("After replace : " + list.ToString());

        // 6. Clean up
        list.Clear();
        doc.Dispose();
    }
}
