using System;
using Aspose.Svg;                 // SVG document classes
using Aspose.Svg.DataTypes;      // SVGTransform, SVGTransformList, SVGMatrix

class Program
{
    static void Main()
    {
        // 1. Create a fresh SVG document (needed only to get the factory element)
        var doc = new SVGDocument();

        // 2. Create an empty SVGTransform (identity matrix)
        SVGTransform translate = doc.RootElement.CreateSVGTransform();

        // 3. Turn it into a translation of (50, 30) units
        translate.SetTranslate(50f, 30f);

        // 4. Inspect the resulting matrix and type
        Console.WriteLine($"Transform type : {translate.Type}");
        Console.WriteLine($"Matrix values   : {translate.Matrix}");
        Console.WriteLine($"String form     : {translate}");

        // 5. (Optional) put the transform into a list – useful when building a
        //    transform attribute that contains several components.
        var list = new SVGTransformList();
        list.AppendItem(translate);

        // 6. Show the list length
        Console.WriteLine($"List contains {list.Length} item(s).");
    }
}
