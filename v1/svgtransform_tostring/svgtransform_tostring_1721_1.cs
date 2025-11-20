using System;
using Aspose.Svg;
using Aspose.Svg.DataTypes;   // contains SVGTransform

class Program
{
    static void Main()
    {
        // 1️⃣ Create a transform that represents a translation.
        var translate = new SVGTransform();
        translate.SetTranslate(30, 50);   // move 30 units right, 50 units down

        // 2️⃣ Get the textual representation of the transform.
        string text = translate.ToString();

        // 3️⃣ Show the result.
        Console.WriteLine($"SVGTransform description: {text}");
    }
}
