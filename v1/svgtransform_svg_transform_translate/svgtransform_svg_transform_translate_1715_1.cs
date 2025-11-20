using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGTransform, SVGMatrix

class TranslateDemo
{
    static void Main()
    {
        // 1. Create a fresh SVGTransform object
        SVGTransform translateTransform = new SVGTransform();

        // 2. Define a translation of 80 units right and 40 units down
        translateTransform.SetTranslate(80f, 40f);

        // 3. Verify that the type is the translate constant
        Console.WriteLine("Transform type constant: " +
                          SVGTransform.SVG_TRANSFORM_TRANSLATE);   // 2 (value defined by the library)

        // 4. Show the internal matrix – e and f hold the translation amounts
        SVGMatrix m = translateTransform.Matrix;
        Console.WriteLine($"Matrix: a={m.A}, b={m.B}, c={m.C}, d={m.D}, e={m.E}, f={m.F}");

        // 5. Print the textual representation (identical to the SVG attribute)
        Console.WriteLine("SVG syntax: " + translateTransform.ToString());
        // Output: translate(80,40)

        // (Optional) – you could now attach this transform to an element’s
        // transform list, e.g. element.Transform.BaseVal.AppendItem(translateTransform);
    }
}
