using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // SVGTransform lives here

class Program
{
    static void Main()
    {
        // 1. Create a new SVGTransform instance
        SVGTransform translate = new SVGTransform();

        // 2. Define a translation: 80 units right, 40 units down
        translate.SetTranslate(80f, 40f);

        // 3. Verify the transform type and matrix
        Console.WriteLine($"Transform type : {translate.Type}");          // SVG_TRANSFORM_TRANSLATE
        Console.WriteLine($"Matrix values  : {translate.Matrix}");        // a=1 b=0 c=0 d=1 e=80 f=40
        Console.WriteLine($"String form    : {translate}");               // "translate(80,40)"
    }
}
